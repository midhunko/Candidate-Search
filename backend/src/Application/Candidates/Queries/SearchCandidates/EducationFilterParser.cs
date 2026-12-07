namespace Application.Candidates.Queries.SearchCandidates;

/// <summary>
/// Parses and normalizes comma-separated education query values (e.g. "BTech,MTech,MBA")
/// so both dotted ("B.Tech") and undotted ("BTech") inputs map consistently to stored DB values.
/// </summary>
public static class EducationFilterParser
{
    private static readonly Dictionary<string, string> NormalizationMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["btech"] = "B.Tech",
        ["b.tech"] = "B.Tech",
        ["mtech"] = "M.Tech",
        ["m.tech"] = "M.Tech",
        ["mba"] = "MBA",
        ["mca"] = "MCA",
        ["phd"] = "PhD"
    };

    /// <summary>
    /// Normalizes a single education label (returns trimmed input if not in the known map).
    /// </summary>
    public static string? NormalizeSingle(string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return null;
        }

        var trimmed = rawValue.Trim();
        return NormalizationMap.TryGetValue(trimmed, out var canonical) ? canonical : trimmed;
    }

    /// <summary>
    /// Splits a comma-separated education string into distinct, normalized values
    /// ready for a single SQL IN / ANY(...) query.
    /// </summary>
    public static IReadOnlyList<string> Parse(string? rawEducation)
    {
        if (string.IsNullOrWhiteSpace(rawEducation))
        {
            return [];
        }

        return rawEducation
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(NormalizeSingle)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
