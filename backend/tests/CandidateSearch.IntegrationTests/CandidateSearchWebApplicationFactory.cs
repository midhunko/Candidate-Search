using Application.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using Persistence;
using Persistence.Seed;

namespace CandidateSearch.IntegrationTests;

/// <summary>
/// Boots the real ASP.NET Core API against a dedicated PostgreSQL test database
/// and captures EF Core SQL logs for query assertions.
/// </summary>
public sealed class CandidateSearchWebApplicationFactory
    : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string TestIssuer = "CandidateSearch.API";
    public const string TestAudience = "CandidateSearch.Client";
    public const string TestSigningKey = "integration-test-secret-signing-key-min-32-chars";

    private static string TestConnectionString =>
        Environment.GetEnvironmentVariable("CANDIDATE_SEARCH_TEST_CONNECTION")
        ?? "Host=localhost;Port=5432;Database=candidate_search_test;Username=postgres;Password=postgres";

    public SqlCaptureLoggerProvider SqlCapture { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // UseSetting populates host configuration before Program.cs reads builder.Configuration.
        builder.UseSetting("ConnectionStrings:DefaultConnection", TestConnectionString);
        builder.UseSetting("Jwt:Issuer", TestIssuer);
        builder.UseSetting("Jwt:Audience", TestAudience);
        builder.UseSetting("Jwt:SigningKey", TestSigningKey);
        builder.UseSetting("Jwt:ExpiresInSeconds", "3600");
        builder.UseSetting("SeedData:Enabled", "false");

        builder.ConfigureLogging(logging =>
        {
            logging.AddProvider(SqlCapture);
            logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Information);
        });
    }

    public async Task InitializeAsync()
    {
        await EnsureTestDatabaseExistsAsync();
        await ResetAndSeedDatabaseAsync();
    }

    private static async Task EnsureTestDatabaseExistsAsync()
    {
        var builder = new NpgsqlConnectionStringBuilder(TestConnectionString);
        var databaseName = builder.Database;
        if (string.IsNullOrWhiteSpace(databaseName))
        {
            return;
        }

        // Connect to the default "postgres" maintenance DB to create the test DB if missing.
        builder.Database = "postgres";
        await using var conn = new NpgsqlConnection(builder.ConnectionString);
        await conn.OpenAsync();

        await using var checkCmd = new NpgsqlCommand(
            "SELECT 1 FROM pg_database WHERE datname = @name;", conn);
        checkCmd.Parameters.AddWithValue("name", databaseName);

        var exists = await checkCmd.ExecuteScalarAsync() is not null;
        if (!exists)
        {
            var safeDbName = databaseName.Replace("\"", "\"\"");
            await using var createCmd = new NpgsqlCommand($"CREATE DATABASE \"{safeDbName}\";", conn);
            await createCmd.ExecuteNonQueryAsync();
        }
    }

    public async Task ResetAndSeedDatabaseAsync()
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await dbContext.Database.MigrateAsync();
        await dbContext.Database.ExecuteSqlRawAsync("TRUNCATE TABLE candidates RESTART IDENTITY;");
        await CandidateSeeder.SeedAsync(dbContext, passwordHasher);
        SqlCapture.Clear();
    }

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
    }
}
