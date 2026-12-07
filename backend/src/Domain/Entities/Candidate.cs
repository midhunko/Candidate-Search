namespace Domain.Entities;

/// <summary>
/// Represents a registered user and searchable candidate profile.
/// Every registered user is also a candidate, and is excluded from their own search results.
/// </summary>
public class Candidate
{
    public int Id { get; set; }

    /// <summary>
    /// Normalized lowercase email address used for login. Must be unique.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// BCrypt hash of the user's password. Never store plain-text passwords.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Stored as a date instead of a fixed age integer so age stays accurate over time.
    /// Nullable because minimal registration only requires email and password.
    /// </summary>
    public DateOnly? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? Location { get; set; }

    public string? Education { get; set; }

    /// <summary>
    /// UTC timestamp when the candidate profile was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// UTC timestamp of the candidate's most recent successful login.
    /// Remains null until the candidate logs in for the first time.
    /// </summary>
    public DateTime? LastLoginAt { get; set; }
}
