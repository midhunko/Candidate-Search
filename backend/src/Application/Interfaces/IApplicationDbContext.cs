using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Interfaces;

/// <summary>
/// Abstraction over the EF Core database context so the Application layer
/// can compose SQL-translated queries without depending on Persistence directly.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<Candidate> Candidates { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
