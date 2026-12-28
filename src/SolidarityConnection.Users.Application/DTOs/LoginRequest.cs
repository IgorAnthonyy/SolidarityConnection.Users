namespace SolidarityConnection.Users.Application.DTOs;

public sealed record LoginRequest(
    string Email,
    string Password);
