namespace GolfProgress.Api.Dtos.Auth;

public record AuthResponse(string Token, DateTime ExpiresAt, int UserId, string Email);