namespace SolidarityConnection.Users.Application.DTOs;

public sealed record AuthTokenResponse(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn,
    string TokenType);
