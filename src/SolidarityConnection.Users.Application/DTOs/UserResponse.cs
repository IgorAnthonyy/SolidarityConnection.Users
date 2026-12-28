namespace SolidarityConnection.Users.Application.DTOs;

public sealed record UserResponse(
    Guid Id,
    string FullName,
    string Email,
    string Cpf,
    string Role,
    DateTimeOffset CreatedAt);
