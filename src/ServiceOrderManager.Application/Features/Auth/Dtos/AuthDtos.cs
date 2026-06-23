namespace ServiceOrderManager.Application.Features.Auth.Dtos;

public record RegisterRequest(string Name, string Email, string Password);

public record LoginRequest(string Email, string Password);

public record AuthUserDto(Guid Id, string Name, string Email);

public record AuthResponse(string Token, DateTime ExpiresAt, AuthUserDto User);
