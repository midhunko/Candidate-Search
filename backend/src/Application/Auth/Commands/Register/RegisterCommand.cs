using MediatR;

namespace Application.Auth.Commands.Register;

/// <summary>
/// Command to register a new candidate account.
/// Profile fields beyond Email and Password are optional so minimal registration payloads succeed.
/// </summary>
public sealed record RegisterCommand(
    string Email,
    string Password,
    string? Name = null,
    int? Age = null,
    DateOnly? DateOfBirth = null,
    string? Gender = null,
    string? Location = null,
    string? Education = null) : IRequest<RegisterResultDto>;
