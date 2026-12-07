using Domain.Entities;

namespace Application.Interfaces;

public sealed record JwtTokenResult(string Token, int ExpiresInSeconds);

/// <summary>
/// Generates signed JWT access tokens for authenticated candidates.
/// </summary>
public interface IJwtTokenService
{
    JwtTokenResult GenerateToken(Candidate candidate);
}
