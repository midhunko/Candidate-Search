using Application.Candidates.Queries.SearchCandidates;
using Application.Interfaces;
using Domain.Entities;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace CandidateSearch.UnitTests;

public sealed class SearchCandidatesHandlerTests : IAsyncLifetime
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _dbContext;

    public SearchCandidatesHandlerTests()
    {
        // SQLite in-memory tests real SQL translation (WHERE, IN, ORDER BY, LIMIT/OFFSET).
        _connection = new SqliteConnection("Filename=:memory:");
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new ApplicationDbContext(options);
    }

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        await _dbContext.Database.EnsureCreatedAsync();
        await SeedTestCandidatesAsync();
    }

    public async Task DisposeAsync()
    {
        await _dbContext.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task Handle_ExcludesCurrentLoggedInCandidate()
    {
        var handler = CreateHandler(currentCandidateId: 1);

        var result = await handler.Handle(new SearchCandidatesQuery(Page: 1, PageSize: 20), CancellationToken.None);

        result.TotalCount.Should().Be(4);
        result.Items.Should().NotContain(c => c.Id == 1);
    }

    [Fact]
    public async Task Handle_FiltersByEducationMultiSelect_CaseAndDotInsensitive()
    {
        var handler = CreateHandler(currentCandidateId: 1);

        var result = await handler.Handle(
            new SearchCandidatesQuery(Education: "BTech,MTech,MBA"),
            CancellationToken.None);

        result.Items.Select(x => x.Name).Should().BeEquivalentTo(["Anjali", "Rahul", "Meera"]);
    }

    [Fact]
    public async Task Handle_FiltersByAgeRange_Inclusive()
    {
        var handler = CreateHandler(currentCandidateId: 1);

        var result = await handler.Handle(
            new SearchCandidatesQuery(MinAge: 28, MaxAge: 32),
            CancellationToken.None);

        result.Items.Select(x => x.Name).Should().BeEquivalentTo(["Anjali", "Rahul"]);
    }

    [Fact]
    public async Task Handle_FiltersByGenderAndPartialLocation()
    {
        var handler = CreateHandler(currentCandidateId: 1);

        var result = await handler.Handle(
            new SearchCandidatesQuery(Gender: "female", Location: "koch"),
            CancellationToken.None);

        result.Items.Should().ContainSingle(x => x.Name == "Anjali");
    }

    [Fact]
    public async Task Handle_CreatedDateRange_IncludesRecordsLateOnEndDate()
    {
        var handler = CreateHandler(currentCandidateId: 1);

        var result = await handler.Handle(
            new SearchCandidatesQuery(
                CreatedFrom: new DateOnly(2026, 9, 10),
                CreatedTo: new DateOnly(2026, 9, 15)),
            CancellationToken.None);

        result.Items.Select(x => x.Name).Should().BeEquivalentTo(["Anjali", "Rahul"]);
    }

    [Fact]
    public async Task Handle_LastLoginDateRange_ExcludesNeverLoggedInCandidates()
    {
        var handler = CreateHandler(currentCandidateId: 1);

        var result = await handler.Handle(
            new SearchCandidatesQuery(
                LastLoginFrom: new DateOnly(2026, 9, 1),
                LastLoginTo: new DateOnly(2026, 9, 30)),
            CancellationToken.None);

        result.Items.Should().NotContain(x => x.Name == "NeverLoggedIn");
        result.Items.Select(x => x.Name).Should().BeEquivalentTo(["Anjali", "Rahul"]);
    }

    [Fact]
    public async Task Handle_SortsByAgeAscending_AndPaginates()
    {
        var handler = CreateHandler(currentCandidateId: 1);

        var page1 = await handler.Handle(
            new SearchCandidatesQuery(Page: 1, PageSize: 2, SortBy: "age", SortOrder: "asc"),
            CancellationToken.None);

        var page2 = await handler.Handle(
            new SearchCandidatesQuery(Page: 2, PageSize: 2, SortBy: "age", SortOrder: "asc"),
            CancellationToken.None);

        page1.TotalCount.Should().Be(4);
        page1.Items.Select(x => x.Name).Should().Equal("Meera", "Anjali");
        page2.Items.Select(x => x.Name).Should().Equal("Rahul", "NeverLoggedIn");
    }

    private SearchCandidatesHandler CreateHandler(int currentCandidateId)
    {
        return new SearchCandidatesHandler(_dbContext, new FakeCurrentUserService(currentCandidateId));
    }

    private async Task SeedTestCandidatesAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var candidates = new List<Candidate>
        {
            new()
            {
                Id = 1,
                Email = "caller@example.com",
                PasswordHash = "hash",
                Name = "Caller",
                DateOfBirth = today.AddYears(-29),
                Gender = "Male",
                Location = "Kochi",
                Education = "B.Tech",
                CreatedAt = new DateTime(2026, 9, 1, 10, 0, 0, DateTimeKind.Utc),
                LastLoginAt = new DateTime(2026, 9, 20, 10, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                Id = 2,
                Email = "anjali@example.com",
                PasswordHash = "hash",
                Name = "Anjali",
                DateOfBirth = today.AddYears(-28),
                Gender = "Female",
                Location = "Kochi",
                Education = "M.Tech",
                CreatedAt = new DateTime(2026, 9, 10, 10, 0, 0, DateTimeKind.Utc),
                LastLoginAt = new DateTime(2026, 9, 21, 12, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                Id = 3,
                Email = "rahul@example.com",
                PasswordHash = "hash",
                Name = "Rahul",
                DateOfBirth = today.AddYears(-30),
                Gender = "Male",
                Location = "Kochi",
                Education = "MBA",
                CreatedAt = new DateTime(2026, 9, 15, 23, 30, 0, DateTimeKind.Utc),
                LastLoginAt = new DateTime(2026, 9, 22, 8, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                Id = 4,
                Email = "meera@example.com",
                PasswordHash = "hash",
                Name = "Meera",
                DateOfBirth = today.AddYears(-24),
                Gender = "Female",
                Location = "Bengaluru",
                Education = "B.Tech",
                CreatedAt = new DateTime(2026, 9, 16, 0, 0, 0, DateTimeKind.Utc),
                LastLoginAt = new DateTime(2026, 8, 15, 9, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                Id = 5,
                Email = "never@example.com",
                PasswordHash = "hash",
                Name = "NeverLoggedIn",
                DateOfBirth = today.AddYears(-36),
                Gender = "Male",
                Location = "Chennai",
                Education = "PhD",
                CreatedAt = new DateTime(2026, 9, 2, 10, 0, 0, DateTimeKind.Utc),
                LastLoginAt = null
            }
        };

        await _dbContext.Candidates.AddRangeAsync(candidates);
        await _dbContext.SaveChangesAsync();
    }

    private sealed class FakeCurrentUserService(int candidateId) : ICurrentUserService
    {
        public int? CandidateId => candidateId;
    }
}
