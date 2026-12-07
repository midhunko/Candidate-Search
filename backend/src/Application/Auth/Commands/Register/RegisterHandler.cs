using Application.Candidates.Queries.SearchCandidates;
using Application.Common.Exceptions;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Auth.Commands.Register;

public sealed class RegisterHandler : IRequestHandler<RegisterCommand, RegisterResultDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterHandler(IApplicationDbContext dbContext, IPasswordHasher passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task<RegisterResultDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var emailExists = await _dbContext.Candidates
            .AnyAsync(c => c.Email == normalizedEmail, cancellationToken);

        if (emailExists)
        {
            throw new ConflictException("An account with this email address already exists.");
        }

        // Fall back to the email prefix when a minimal registration request omits Name.
        var displayName = string.IsNullOrWhiteSpace(request.Name)
            ? normalizedEmail.Split('@')[0]
            : request.Name.Trim();

        // Derive DateOfBirth from Age if only Age was supplied.
        var dob = request.DateOfBirth;
        if (!dob.HasValue && request.Age.HasValue)
        {
            dob = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-request.Age.Value);
        }

        var candidate = new Candidate
        {
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.Hash(request.Password),
            Name = displayName,
            DateOfBirth = dob,
            Gender = string.IsNullOrWhiteSpace(request.Gender) ? null : request.Gender.Trim(),
            Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim(),
            Education = EducationFilterParser.NormalizeSingle(request.Education),
            CreatedAt = DateTime.UtcNow,
            LastLoginAt = null
        };

        _dbContext.Candidates.Add(candidate);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new RegisterResultDto(candidate.Id, candidate.Email, candidate.Name, candidate.CreatedAt);
    }
}
