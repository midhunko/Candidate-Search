namespace Application.Common.Models;

/// <summary>
/// Standard paginated API response envelope matching the assessment contract.
/// </summary>
public sealed class PaginatedResult<T>
{
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public IReadOnlyList<T> Items { get; init; } = [];
}
