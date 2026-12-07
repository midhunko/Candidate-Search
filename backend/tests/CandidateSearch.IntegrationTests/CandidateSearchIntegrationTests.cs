using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Application.Auth.Commands.Login;
using Application.Auth.Commands.Register;
using Application.Candidates.Queries.SearchCandidates;
using Application.Common.Models;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Persistence;
using Xunit.Abstractions;

namespace CandidateSearch.IntegrationTests;

public sealed class CandidateSearchIntegrationTests
    : IClassFixture<CandidateSearchWebApplicationFactory>
{
    private readonly CandidateSearchWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly ITestOutputHelper _output;

    public CandidateSearchIntegrationTests(
        CandidateSearchWebApplicationFactory factory,
        ITestOutputHelper output)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _output = output;
    }

    [Fact]
    public async Task Register_DuplicateEmail_Returns409_AndStoresHashedPassword()
    {
        await _factory.ResetAndSeedDatabaseAsync();

        var uniqueEmail = "unique.register@example.com";
        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new { email = uniqueEmail, password = "Password@123" });

        registerResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        // Verify password stored in PostgreSQL is BCrypt-hashed, never plain text.
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var saved = await db.Candidates.SingleAsync(c => c.Email == uniqueEmail);
            saved.PasswordHash.Should().NotBe("Password@123");
            saved.PasswordHash.Should().StartWith("$2");
        }

        // Duplicate registration must return 409 Conflict.
        var duplicateResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new { email = "UNIQUE.REGISTER@example.com", password = "Password@123" });

        duplicateResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Register_WeakPasswordOrMissingFields_Returns400()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new { email = "not-an-email", password = "123" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        json.RootElement.GetProperty("status").GetInt32().Should().Be(400);
        json.RootElement.TryGetProperty("errors", out var errors).Should().BeTrue();
        errors.TryGetProperty("email", out _).Should().BeTrue();
        errors.TryGetProperty("password", out _).Should().BeTrue();
    }

    [Fact]
    public async Task Login_InvalidCredentials_ReturnsGeneric401()
    {
        var wrongPasswordResp = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new { email = "tester@example.com", password = "WrongPassword@123" });

        var unknownEmailResp = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new { email = "doesnotexist@example.com", password = "Password@123" });

        wrongPasswordResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        unknownEmailResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var wrongBody = JsonDocument.Parse(await wrongPasswordResp.Content.ReadAsStringAsync());
        var unknownBody = JsonDocument.Parse(await unknownEmailResp.Content.ReadAsStringAsync());

        wrongBody.RootElement.GetProperty("detail").GetString()
            .Should().Be(unknownBody.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Login_Success_UpdatesLastLoginAtAndMatchesExp()
    {
        await _factory.ResetAndSeedDatabaseAsync();
        var beforeLogin = DateTime.UtcNow.AddSeconds(-2);

        var response = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new { email = "tester@example.com", password = "Password@123" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        payload.Should().NotBeNull();
        payload!.ExpiresIn.Should().Be(3600);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(payload.Token);
        var expClaim = jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Exp).Value;
        var iatClaim = jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Nbf).Value;
        (long.Parse(expClaim) - long.Parse(iatClaim)).Should().Be(payload.ExpiresIn);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var user = await db.Candidates.SingleAsync(c => c.Email == "tester@example.com");
        user.LastLoginAt.Should().NotBeNull();
        user.LastLoginAt!.Value.Should().BeAfter(beforeLogin);
    }

    [Fact]
    public async Task Search_UnauthenticatedOrMalformedOrExpiredToken_Returns401()
    {
        // 1. No Authorization header
        _client.DefaultRequestHeaders.Authorization = null;
        var noHeaderResp = await _client.GetAsync("/api/candidates/search");
        noHeaderResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // 2. Malformed token
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "not.a.valid.jwt");
        var malformedResp = await _client.GetAsync("/api/candidates/search");
        malformedResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // 3. Expired token signed with the real key
        var expiredToken = CreateExpiredJwt(candidateId: 1, email: "tester@example.com");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", expiredToken);
        var expiredResp = await _client.GetAsync("/api/candidates/search");
        expiredResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Search_ExcludesLoggedInCandidate()
    {
        await _factory.ResetAndSeedDatabaseAsync();
        await AuthenticateAsAsync("tester@example.com", "Password@123");

        var response = await _client.GetAsync("/api/candidates/search?page=1&pageSize=50");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<PaginatedResult<CandidateDto>>();
        result.Should().NotBeNull();
        result!.TotalCount.Should().Be(34); // 35 seeded minus caller ID 1
        result.Items.Should().NotContain(c => c.Id == 1);
    }

    [Fact]
    public async Task Search_EducationMultiSelect_ExecutesSingleSqlIn()
    {
        await _factory.ResetAndSeedDatabaseAsync();
        await AuthenticateAsAsync("tester@example.com", "Password@123");
        _factory.SqlCapture.Clear();

        var response = await _client.GetAsync("/api/candidates/search?education=B.Tech, M.Tech,MBA&pageSize=50");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<PaginatedResult<CandidateDto>>();
        result.Should().NotBeNull();
        result!.Items.Should().NotBeEmpty();
        result.Items.Select(c => c.Education).Distinct()
            .Should().BeSubsetOf(["B.Tech", "M.Tech", "MBA"]);

        // Verify EF Core / Npgsql executed a single SQL query with ANY(...) / IN (...) for education.
        var searchSql = _factory.SqlCapture.CapturedCommands
            .Where(sql => sql.Contains("FROM candidates", StringComparison.OrdinalIgnoreCase) &&
                          sql.Contains("LIMIT", StringComparison.OrdinalIgnoreCase))
            .ToList();

        searchSql.Should().ContainSingle();
        searchSql[0].Should().Contain("education");
        searchSql[0].Should().Contain("ANY");
    }

    [Fact]
    public async Task Search_LastLoginRange_ExcludesNulls()
    {
        await _factory.ResetAndSeedDatabaseAsync();
        await AuthenticateAsAsync("tester@example.com", "Password@123");

        var response = await _client.GetAsync(
            "/api/candidates/search?lastLoginFrom=2026-09-01&lastLoginTo=2026-09-22&pageSize=50");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<PaginatedResult<CandidateDto>>();
        result.Should().NotBeNull();
        result!.Items.Should().NotBeEmpty();
        result.Items.Should().NotContain(c => c.LastLoginAt == null);
        result.Items.Should().NotContain(c => c.Name.StartsWith("Never Login"));
    }

    [Fact]
    public async Task Search_CreatedDateRange_IsInclusive()
    {
        await _factory.ResetAndSeedDatabaseAsync();
        await AuthenticateAsAsync("tester@example.com", "Password@123");

        var response = await _client.GetAsync(
            "/api/candidates/search?createdFrom=2026-09-01&createdTo=2026-09-22&pageSize=50");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<PaginatedResult<CandidateDto>>();
        result.Should().NotBeNull();
        // Created on 2026-09-01 00:00:00Z and 2026-09-22 23:59:59Z must be included.
        result!.Items.Should().Contain(c => c.Name == "Anjali Age25");
        result.Items.Should().Contain(c => c.Name == "Meera Age32");
        // Created on 2026-09-23 00:00:00Z must NOT be included.
        result.Items.Should().NotContain(c => c.Name == "Vikram Age33");
    }

    [Fact]
    public async Task Search_PaginationAndSorting_ExecutedAtDbLevel_AndSqlVerified()
    {
        await _factory.ResetAndSeedDatabaseAsync();
        await AuthenticateAsAsync("tester@example.com", "Password@123");

        // 1. Partial second page (page=2&pageSize=20 -> 14 remaining items out of 34).
        var page2Resp = await _client.GetAsync("/api/candidates/search?page=2&pageSize=20");
        page2Resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var page2 = await page2Resp.Content.ReadFromJsonAsync<PaginatedResult<CandidateDto>>();
        page2!.Page.Should().Be(2);
        page2.PageSize.Should().Be(20);
        page2.TotalCount.Should().Be(34);
        page2.Items.Count.Should().Be(14);

        // 2. Default sort order (createdAt DESC).
        var defaultResp = await _client.GetAsync("/api/candidates/search?page=1&pageSize=10");
        var defaultResult = await defaultResp.Content.ReadFromJsonAsync<PaginatedResult<CandidateDto>>();
        var createdDates = defaultResult!.Items.Select(c => c.CreatedAt).ToList();
        createdDates.Should().BeInDescendingOrder();

        // 3. Combined query from Section 3 & SQL inspection.
        var combinedPage1Resp = await _client.GetAsync(
            "/api/candidates/search?minAge=25&maxAge=32&education=B.Tech,MBA&sortBy=age&sortOrder=asc&page=1&pageSize=5");
        combinedPage1Resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var combinedPage1 = await combinedPage1Resp.Content.ReadFromJsonAsync<PaginatedResult<CandidateDto>>();
        combinedPage1!.Items.Should().NotBeEmpty();
        combinedPage1.Items.Should().OnlyContain(c =>
            c.Age >= 25 && c.Age <= 32 && (c.Education == "B.Tech" || c.Education == "MBA"));
        combinedPage1.Items.Select(c => c.Age!.Value).Should().BeInAscendingOrder();

        _factory.SqlCapture.Clear();
        var combinedResp = await _client.GetAsync(
            "/api/candidates/search?minAge=25&maxAge=32&education=B.Tech,MBA&sortBy=age&sortOrder=asc&page=2&pageSize=10");
        combinedResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var dataSql = _factory.SqlCapture.CapturedCommands
            .Single(sql => sql.Contains("FROM candidates", StringComparison.OrdinalIgnoreCase) &&
                           sql.Contains("LIMIT", StringComparison.OrdinalIgnoreCase));

        _output.WriteLine("=== Captured PostgreSQL Query ===");
        _output.WriteLine(dataSql);

        dataSql.Should().Contain("c.id <>");
        dataSql.Should().Contain("c.date_of_birth");
        dataSql.Should().Contain("c.education");
        dataSql.Should().Contain("ORDER BY");
        dataSql.Should().Contain("LIMIT");
        dataSql.Should().Contain("OFFSET");
    }

    private async Task AuthenticateAsAsync(string email, string password)
    {
        var loginResp = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginCommand(email, password));
        loginResp.EnsureSuccessStatusCode();

        var loginPayload = await loginResp.Content.ReadFromJsonAsync<LoginResponseDto>();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", loginPayload!.Token);
    }

    private static string CreateExpiredJwt(int candidateId, string email)
    {
        var now = DateTime.UtcNow.AddMinutes(-10);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, candidateId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(CandidateSearchWebApplicationFactory.TestSigningKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: CandidateSearchWebApplicationFactory.TestIssuer,
            audience: CandidateSearchWebApplicationFactory.TestAudience,
            claims: claims,
            notBefore: now.AddMinutes(-5),
            expires: now,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
