namespace Application.Interfaces;

/// <summary>
/// Hashes and verifies user passwords using a secure one-way hashing algorithm.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}
