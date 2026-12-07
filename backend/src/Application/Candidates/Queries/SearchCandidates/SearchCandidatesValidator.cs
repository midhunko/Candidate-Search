using FluentValidation;

namespace Application.Candidates.Queries.SearchCandidates;

public sealed class SearchCandidatesValidator : AbstractValidator<SearchCandidatesQuery>
{
    private static readonly string[] AllowedSortFields = ["createdat", "lastloginat", "age"];
    private static readonly string[] AllowedSortOrders = ["asc", "desc"];

    public SearchCandidatesValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("PageSize must be between 1 and 100.");

        RuleFor(x => x.MinAge)
            .InclusiveBetween(18, 100)
            .When(x => x.MinAge.HasValue);

        RuleFor(x => x.MaxAge)
            .InclusiveBetween(18, 100)
            .When(x => x.MaxAge.HasValue);

        RuleFor(x => x)
            .Must(x => x.MinAge <= x.MaxAge)
            .WithMessage("minAge cannot be greater than maxAge.")
            .When(x => x.MinAge.HasValue && x.MaxAge.HasValue);

        RuleFor(x => x)
            .Must(x => x.CreatedFrom <= x.CreatedTo)
            .WithMessage("createdFrom cannot be after createdTo.")
            .When(x => x.CreatedFrom.HasValue && x.CreatedTo.HasValue);

        RuleFor(x => x)
            .Must(x => x.LastLoginFrom <= x.LastLoginTo)
            .WithMessage("lastLoginFrom cannot be after lastLoginTo.")
            .When(x => x.LastLoginFrom.HasValue && x.LastLoginTo.HasValue);

        RuleFor(x => x.SortBy)
            .Must(sortBy => AllowedSortFields.Contains(sortBy!.Trim().ToLowerInvariant()))
            .WithMessage("sortBy must be one of: createdAt, lastLoginAt, age.")
            .When(x => !string.IsNullOrWhiteSpace(x.SortBy));

        RuleFor(x => x.SortOrder)
            .Must(order => AllowedSortOrders.Contains(order!.Trim().ToLowerInvariant()))
            .WithMessage("sortOrder must be 'asc' or 'desc'.")
            .When(x => !string.IsNullOrWhiteSpace(x.SortOrder));
    }
}
