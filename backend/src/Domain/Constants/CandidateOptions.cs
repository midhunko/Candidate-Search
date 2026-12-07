namespace Domain.Constants;

/// <summary>
/// Standard education and gender values used across validation, normalization, and seed data.
/// </summary>
public static class CandidateOptions
{
    public static readonly string[] EducationLevels =
    [
        "B.Tech",
        "M.Tech",
        "MBA",
        "MCA",
        "PhD"
    ];

    public static readonly string[] Genders =
    [
        "Female",
        "Male",
        "Non-binary",
        "Other"
    ];
}
