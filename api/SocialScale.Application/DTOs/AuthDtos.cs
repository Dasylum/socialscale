namespace SocialScale.Application.DTOs;

public record RegisterRequest(string Email, string Username, string DisplayName, string Password);

public record LoginRequest(string EmailOrUsername, string Password);

public record AuthResponse(string AccessToken, DateTime ExpiresAt, UserSummaryDto User);
