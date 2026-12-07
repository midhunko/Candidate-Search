namespace Application.Auth.Commands.Login;

public sealed record LoginResponseDto(string Token, int ExpiresIn);
