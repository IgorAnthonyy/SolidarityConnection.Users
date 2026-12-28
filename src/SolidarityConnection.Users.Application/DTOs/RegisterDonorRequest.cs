namespace SolidarityConnection.Users.Application.DTOs;

public sealed record RegisterDonorRequest(
    string FullName,
    string Email,
    string Cpf,
    string Password);
