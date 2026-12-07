namespace Application.Interfaces;

/// <summary>
/// Reads the currently authenticated candidate's ID from the HTTP request's JWT claims.
/// </summary>
public interface ICurrentUserService
{
    int? CandidateId { get; }
}
