namespace Application.Common.Exceptions;

/// <summary>
/// Thrown when an operation violates a uniqueness constraint (maps to HTTP 409 Conflict).
/// </summary>
public sealed class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
