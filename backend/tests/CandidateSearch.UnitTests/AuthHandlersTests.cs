using Application.Auth.Commands.Login;
using Application.Auth.Commands.Register;
using Application.Common.Exceptions;
using Application.Interfaces;
using Domain.Entities;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace CandidateSearch.UnitTests;

public sealed class AuthHandlersTests : IAsyncLifetime
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _dbContext;
    private readonly FakePasswordHasher _passwordHasher = new();
    private readonly FakeJwtTokenService _jwtService = new();

    public AuthHandlersTests()
    {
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
    }

    public async Task DisposeAsync()
    {
        await _dbContext.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task Register_HashesPassword_AndThrowsConflictOnDuplicateEmail()
    {
        var handler = new RegisterHandler(_dbContext, _passwordHasher);

        var created = await handler.Handle(
            new RegisterCommand("User@Example.com", "Password@123"),
            CancellationToken.None);

        created.Email.Should().Be("user@example.com");
        created.Name.Should().Be("user");

        var saved = await _dbContext.Candidates.SingleAsync(c => c.Id == created.Id);
        saved.PasswordHash.Should().NotBe("Password@123");

        Func<Task> duplicateAttempt = () => handler.Handle(
            new RegisterCommand("user@example.com", "Password@123"),
            CancellationToken.None);

        await duplicateAttempt.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Login_UpdatesLastLoginAt_AndThrowsUnauthorizedOnBadPassword()
    {
        var registerHandler = new RegisterHandler(_dbContext, _passwordHasher);
        await registerHandler.Handle(
            new RegisterCommand("login@example.com", "Password@123"),
            CancellationToken.None);

        var loginHandler = new LoginHandler(_dbContext, _passwordHasher, _jwtService);

        Func<Task> wrongPassword = () => loginHandler.Handle(
            new LoginCommand("login@example.com", "Wrong@123"),
            CancellationToken.None);

        await wrongPassword.Should().ThrowAsync<UnauthorizedException>();

        var result = await loginHandler.Handle(
            new LoginCommand("login@example.com", "Password@123"),
            CancellationToken.None);

        result.Token.Should().Be("fake-jwt-token");
        result.ExpiresIn.Should().Be(3600);

        var updated = await _dbContext.Candidates.SingleAsync(c => c.Email == "login@example.com");
        updated.LastLoginAt.Should().NotBeNull();
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => $"hashed:{password}";
        public bool Verify(string password, string passwordHash) => passwordHash == $"hashed:{password}";
    }

    private sealed class FakeJwtTokenService : IJwtTokenService
    {
        public JwtTokenResult GenerateToken(Candidate candidate) => new("fake-jwt-token", 3600);
    }
}
