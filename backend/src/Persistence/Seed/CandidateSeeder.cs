using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Seed;

/// <summary>
/// Populates deterministic candidate records for local development and QA.
/// Includes specific boundary cases (tester@example.com at ID 1, boundary ages 24/25/32/33,
/// boundary created dates, and null last_login_at rows).
/// </summary>
public static class CandidateSeeder
{
    private static readonly string[] FirstNames =
    [
        "Anjali", "Rahul", "Sneha", "Arjun", "Meera", "Karthik", "Divya", "Vikram",
        "Neha", "Rohan", "Priya", "Aditya", "Kavya", "Nikhil", "Pooja", "Siddharth",
        "Aishwarya", "Varun", "Lakshmi", "Deepak", "Nandini", "Pranav", "Shruti", "Manish"
    ];

    private static readonly string[] LastNames =
    [
        "Nair", "Menon", "Sharma", "Verma", "Iyer", "Pillai", "Reddy", "Kulkarni",
        "Patel", "Das", "Rao", "Joshi", "Thomas", "George", "Bhat", "Kapoor"
    ];

    private static readonly string[] Locations =
    [
        "Kochi", "Bengaluru", "Chennai", "Mumbai", "Hyderabad", "Pune"
    ];

    public static async Task SeedAsync(
        ApplicationDbContext dbContext,
        IPasswordHasher passwordHasher,
        CancellationToken cancellationToken = default)
    {
        if (await dbContext.Candidates.AnyAsync(cancellationToken))
        {
            return;
        }

        // Precompute one BCrypt hash for seeded accounts so startup stays fast.
        var sharedPasswordHash = passwordHasher.Hash("Password@123");
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var candidates = new List<Candidate>(36)
        {
            // ID 1: Primary caller account specified in the QA test plan.
            new()
            {
                Email = "tester@example.com",
                PasswordHash = sharedPasswordHash,
                Name = "Tester Candidate",
                DateOfBirth = today.AddYears(-29),
                Gender = "Male",
                Location = "Kochi",
                Education = "B.Tech",
                CreatedAt = new DateTime(2026, 9, 1, 9, 0, 0, DateTimeKind.Utc),
                LastLoginAt = new DateTime(2026, 9, 20, 10, 0, 0, DateTimeKind.Utc)
            },
            // Secondary UI demo account kept for quick login convenience.
            new()
            {
                Email = "demo@example.com",
                PasswordHash = sharedPasswordHash,
                Name = "Demo Candidate",
                DateOfBirth = today.AddYears(-29),
                Gender = "Female",
                Location = "Kochi",
                Education = "M.Tech",
                CreatedAt = new DateTime(2026, 9, 10, 10, 0, 0, DateTimeKind.Utc),
                LastLoginAt = new DateTime(2026, 9, 21, 12, 30, 0, DateTimeKind.Utc)
            },
            // Boundary ages (24, 25, 32, 33) for minAge=25&maxAge=32 verification.
            new()
            {
                Email = "age24@example.com",
                PasswordHash = sharedPasswordHash,
                Name = "Aarav Age24",
                DateOfBirth = today.AddYears(-24),
                Gender = "Male",
                Location = "Kochi",
                Education = "B.Tech",
                CreatedAt = new DateTime(2026, 9, 5, 11, 0, 0, DateTimeKind.Utc),
                LastLoginAt = new DateTime(2026, 9, 15, 9, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                Email = "age25@example.com",
                PasswordHash = sharedPasswordHash,
                Name = "Anjali Age25",
                DateOfBirth = today.AddYears(-25),
                Gender = "Female",
                Location = "Kochi",
                Education = "B.Tech",
                CreatedAt = new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                LastLoginAt = new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                Email = "age32@example.com",
                PasswordHash = sharedPasswordHash,
                Name = "Meera Age32",
                DateOfBirth = today.AddYears(-32),
                Gender = "Female",
                Location = "Bengaluru",
                Education = "MBA",
                CreatedAt = new DateTime(2026, 9, 22, 23, 59, 59, DateTimeKind.Utc),
                LastLoginAt = new DateTime(2026, 9, 22, 23, 59, 59, DateTimeKind.Utc)
            },
            new()
            {
                Email = "age33@example.com",
                PasswordHash = sharedPasswordHash,
                Name = "Vikram Age33",
                DateOfBirth = today.AddYears(-33),
                Gender = "Male",
                Location = "Chennai",
                Education = "M.Tech",
                CreatedAt = new DateTime(2026, 9, 23, 0, 0, 0, DateTimeKind.Utc),
                LastLoginAt = new DateTime(2026, 9, 23, 8, 0, 0, DateTimeKind.Utc)
            },
            // Three explicit candidates with last_login_at = NULL (never logged in).
            new()
            {
                Email = "never1@example.com",
                PasswordHash = sharedPasswordHash,
                Name = "Never Login One",
                DateOfBirth = today.AddYears(-27),
                Gender = "Female",
                Location = "Kochi",
                Education = "MCA",
                CreatedAt = new DateTime(2026, 9, 12, 14, 0, 0, DateTimeKind.Utc),
                LastLoginAt = null
            },
            new()
            {
                Email = "never2@example.com",
                PasswordHash = sharedPasswordHash,
                Name = "Never Login Two",
                DateOfBirth = today.AddYears(-30),
                Gender = "Male",
                Location = "Mumbai",
                Education = "PhD",
                CreatedAt = new DateTime(2026, 9, 14, 16, 0, 0, DateTimeKind.Utc),
                LastLoginAt = null
            },
            new()
            {
                Email = "never3@example.com",
                PasswordHash = sharedPasswordHash,
                Name = "Never Login Three",
                DateOfBirth = today.AddYears(-28),
                Gender = "Non-binary",
                Location = "Bengaluru",
                Education = "B.Tech",
                CreatedAt = new DateTime(2026, 9, 18, 18, 30, 0, DateTimeKind.Utc),
                LastLoginAt = null
            }
        };

        // Add 26 more deterministic candidates (35 total) so page=2&pageSize=20 returns 14 items (34 non-caller).
        var baseDate = new DateTime(2026, 8, 20, 9, 0, 0, DateTimeKind.Utc);
        for (var i = 1; i <= 26; i++)
        {
            var firstName = FirstNames[i % FirstNames.Length];
            var lastName = LastNames[(i * 3) % LastNames.Length];
            var age = 23 + (i % 15); // Ages 23 to 37
            var gender = i % 13 == 0 ? "Other" : (i % 2 == 0 ? "Female" : "Male");
            var location = Locations[i % Locations.Length];
            var education = CandidateOptions.EducationLevels[i % CandidateOptions.EducationLevels.Length];
            var createdAt = baseDate.AddDays(i).AddHours(i % 10);
            DateTime? lastLoginAt = i % 5 == 0 ? null : createdAt.AddDays(2);

            candidates.Add(new Candidate
            {
                Email = $"{firstName.ToLowerInvariant()}.{lastName.ToLowerInvariant()}.{i}@example.com",
                PasswordHash = sharedPasswordHash,
                Name = $"{firstName} {lastName}",
                DateOfBirth = today.AddYears(-age),
                Gender = gender,
                Location = location,
                Education = education,
                CreatedAt = createdAt,
                LastLoginAt = lastLoginAt
            });
        }

        await dbContext.Candidates.AddRangeAsync(candidates, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
