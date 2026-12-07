using Application.Common.Models;
using Application.Common.Normalization;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Candidates.Queries.SearchCandidates;

public sealed class SearchCandidatesHandler
    : IRequestHandler<SearchCandidatesQuery, PaginatedResult<CandidateDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public SearchCandidatesHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task<PaginatedResult<CandidateDto>> Handle(
        SearchCandidatesQuery request,
        CancellationToken cancellationToken)
    {
        // Build a single IQueryable<Candidate> so all filtering, counting, sorting,
        // and pagination execute in PostgreSQL rather than in C# memory.
        var query = _dbContext.Candidates.AsNoTracking();

        // Exclude the currently logged-in candidate directly in the SQL query.
        if (_currentUserService.CandidateId is int currentCandidateId)
        {
            query = query.Where(c => c.Id != currentCandidateId);
        }

        // Compute today's UTC date once so filter boundaries and age projection stay consistent.
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        query = ApplyFilters(query, request, today);
        query = ApplySorting(query, request.SortBy, request.SortOrder);

        var totalCount = await query.CountAsync(cancellationToken);

        var pageRows = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.DateOfBirth,
                c.Gender,
                c.Education,
                c.Location,
                c.CreatedAt,
                c.LastLoginAt
            })
            .ToListAsync(cancellationToken);

        var items = pageRows
            .Select(row => new CandidateDto(
                row.Id,
                row.Name,
                CalculateAge(row.DateOfBirth, today),
                row.Gender,
                row.Education,
                row.Location,
                row.CreatedAt.ToString("yyyy-MM-dd"),
                row.LastLoginAt?.ToString("yyyy-MM-dd")))
            .ToList();

        return new PaginatedResult<CandidateDto>
        {
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            Items = items
        };
    }

    private static IQueryable<Candidate> ApplyFilters(
        IQueryable<Candidate> query,
        SearchCandidatesQuery request,
        DateOnly today)
    {
        // Use DateOnly boundary comparisons instead of computing age per row so PostgreSQL can use indexes.
        if (request.MinAge.HasValue)
        {
            var maxAllowedBirthDate = today.AddYears(-request.MinAge.Value);
            query = query.Where(c => c.DateOfBirth != null && c.DateOfBirth <= maxAllowedBirthDate);
        }

        if (request.MaxAge.HasValue)
        {
            // Anyone born on or before (today - (maxAge + 1) years) has already turned maxAge + 1.
            var minBirthDateExclusive = today.AddYears(-(request.MaxAge.Value + 1));
            query = query.Where(c => c.DateOfBirth != null && c.DateOfBirth > minBirthDateExclusive);
        }

        if (!string.IsNullOrWhiteSpace(request.Gender))
        {
            var gender = request.Gender.Trim().ToLowerInvariant();
            query = query.Where(c => c.Gender != null && c.Gender.ToLower() == gender);
        }

        if (!string.IsNullOrWhiteSpace(request.Location))
        {
            var location = request.Location.Trim().ToLowerInvariant();
            query = query.Where(c => c.Location != null && c.Location.ToLower().Contains(location));
        }

        // Single SQL IN / ANY(...) check for multi-select education values.
        var educations = EducationNormalizer.ParseList(request.Education);
        if (educations.Count > 0)
        {
            query = query.Where(c => c.Education != null && educations.Contains(c.Education));
        }

        if (request.CreatedFrom.HasValue)
        {
            var fromUtc = ToUtcStartOfDay(request.CreatedFrom.Value);
            query = query.Where(c => c.CreatedAt >= fromUtc);
        }

        if (request.CreatedTo.HasValue)
        {
            // Exclusive next-day bound ensures profiles created anytime on CreatedTo are included.
            var toExclusiveUtc = ToUtcStartOfDay(request.CreatedTo.Value.AddDays(1));
            query = query.Where(c => c.CreatedAt < toExclusiveUtc);
        }

        // Candidates who have never logged in (LastLoginAt == null) do not match lastLogin date filters.
        if (request.LastLoginFrom.HasValue)
        {
            var fromUtc = ToUtcStartOfDay(request.LastLoginFrom.Value);
            query = query.Where(c => c.LastLoginAt != null && c.LastLoginAt >= fromUtc);
        }

        if (request.LastLoginTo.HasValue)
        {
            var toExclusiveUtc = ToUtcStartOfDay(request.LastLoginTo.Value.AddDays(1));
            query = query.Where(c => c.LastLoginAt != null && c.LastLoginAt < toExclusiveUtc);
        }

        return query;
    }

    private static IQueryable<Candidate> ApplySorting(
        IQueryable<Candidate> query,
        string? sortBy,
        string? sortOrder)
    {
        var field = sortBy?.Trim().ToLowerInvariant() ?? "createdat";
        var isDescending = !string.Equals(sortOrder?.Trim(), "asc", StringComparison.OrdinalIgnoreCase);

        return field switch
        {
            "lastloginat" => isDescending
                ? query
                    .OrderByDescending(c => c.LastLoginAt.HasValue)
                    .ThenByDescending(c => c.LastLoginAt)
                    .ThenBy(c => c.Id)
                : query
                    .OrderByDescending(c => c.LastLoginAt.HasValue)
                    .ThenBy(c => c.LastLoginAt)
                    .ThenBy(c => c.Id),

            // Younger candidates have a later DateOfBirth, so age sorting inverts DateOfBirth direction.
            "age" => isDescending
                ? query
                    .OrderByDescending(c => c.DateOfBirth.HasValue)
                    .ThenBy(c => c.DateOfBirth)
                    .ThenBy(c => c.Id)
                : query
                    .OrderByDescending(c => c.DateOfBirth.HasValue)
                    .ThenByDescending(c => c.DateOfBirth)
                    .ThenBy(c => c.Id),

            _ => isDescending
                ? query.OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id)
                : query.OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)
        };
    }

    private static DateTime ToUtcStartOfDay(DateOnly date)
    {
        return DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);
    }

    private static int? CalculateAge(DateOnly? dateOfBirth, DateOnly today)
    {
        if (!dateOfBirth.HasValue)
        {
            return null;
        }

        var dob = dateOfBirth.Value;
        var age = today.Year - dob.Year;
        if (dob > today.AddYears(-age))
        {
            age--;
        }

        return age;
    }
}
