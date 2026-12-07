using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Seed;

/// <summary>
/// Populates realistic candidate records for local development and testing.
/// Safe to run repeatedly: skips seeding if candidates already exist.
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
        "Kochi", "Bengaluru", "Chennai", "Hyderabad", "Pune", "Mumbai", "Thiruvananthapuram", "Delhi"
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
        var baseCreatedDate = new DateTime(2026, 8, 1, 9, 0, 0, DateTimeKind.Utc);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var candidates = new List<Candidate>(140)
        {
            // Dedicated demo user documented in README.md for quick login testing.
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
            }
        };

        for (var i = 1; i <= 139; i++)
        {
            var firstName = FirstNames[i % FirstNames.Length];
            var lastName = LastNames[(i * 3) % LastNames.Length];
            var age = 21 + (i % 24); // Ages 21 to 44
            var gender = i % 15 == 0
                ? "Non-binary"
                : (i % 2 == 0 ? "Female" : "Male");

            var location = Locations[i % Locations.Length];
            var education = CandidateOptions.EducationLevels[i % CandidateOptions.EducationLevels.Length];
            var createdAt = baseCreatedDate.AddDays(i % 60).AddHours(i % 12);

            // Leave roughly 25% of candidates with null LastLoginAt to test never-logged-in filtering.
            DateTime? lastLoginAt = i % 4 == 0
                ? null
                : createdAt.AddDays(1 + (i % 15));

            candidates.Add(new Candidate
            {
                Email = $"{firstName.ToLowerInvariant()}.{lastName.ToLowerInvariant()}.{i}@example.com",
                PasswordHash = sharedPasswordHash,
                Name = $"{firstName} {lastName}",
                DateOfBirth = today.AddYears(-age).AddDays(-(i % 180)),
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
