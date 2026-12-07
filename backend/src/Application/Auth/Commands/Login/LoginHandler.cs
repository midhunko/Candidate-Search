using Application.Common.Exceptions;
using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Auth.Commands.Login;

public sealed class LoginHandler : IRequestHandler<LoginCommand, LoginResponseDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginHandler(
        IApplicationDbContext dbContext,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var candidate = await _dbContext.Candidates
            .FirstOrDefaultAsync(c => c.Email == normalizedEmail, cancellationToken);

        // Return the exact same generic error whether email is missing or password is wrong.
        if (candidate is null || !_passwordHasher.Verify(request.Password, candidate.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        // Track last login timestamp on every successful login.
        candidate.LastLoginAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        var tokenResult = _jwtTokenService.GenerateToken(candidate);
        return new LoginResponseDto(tokenResult.Token, tokenResult.ExpiresInSeconds);
    }
}
