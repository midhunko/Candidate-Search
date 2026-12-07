namespace Application.Auth.Commands.Register;

public sealed record RegisterResultDto(
    int Id,
    string Email,
    string Name,
    DateTime CreatedAt);
