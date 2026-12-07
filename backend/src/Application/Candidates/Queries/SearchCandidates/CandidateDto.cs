namespace Application.Candidates.Queries.SearchCandidates;

public sealed record CandidateDto(
    int Id,
    string Name,
    int? Age,
    string? Gender,
    string? Education,
    string? Location,
    string CreatedAt,
    string? LastLoginAt);
