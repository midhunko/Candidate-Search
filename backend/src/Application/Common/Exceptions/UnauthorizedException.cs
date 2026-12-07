namespace Application.Common.Exceptions;

/// <summary>
/// Thrown when authentication fails or the caller's identity cannot be verified (maps to HTTP 401).
/// </summary>
public sealed class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message)
    {
    }
}
