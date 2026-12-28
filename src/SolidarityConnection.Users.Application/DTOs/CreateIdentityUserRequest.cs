namespace SolidarityConnection.Users.Application.DTOs;

public sealed record CreateIdentityUserRequest(
    string FullName,
    string Email,
    string Password,
    string Role);
