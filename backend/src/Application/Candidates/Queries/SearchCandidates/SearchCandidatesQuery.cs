using Application.Common.Models;
using MediatR;

namespace Application.Candidates.Queries.SearchCandidates;

/// <summary>
/// Query parameters for searching, filtering, sorting, and paginating candidates.
/// </summary>
public sealed record SearchCandidatesQuery(
    int Page = 1,
    int PageSize = 20,
    int? MinAge = null,
    int? MaxAge = null,
    string? Gender = null,
    string? Location = null,
    string? Education = null,
    DateOnly? CreatedFrom = null,
    DateOnly? CreatedTo = null,
    DateOnly? LastLoginFrom = null,
    DateOnly? LastLoginTo = null,
    string? SortBy = null,
    string? SortOrder = null) : IRequest<PaginatedResult<CandidateDto>>;
