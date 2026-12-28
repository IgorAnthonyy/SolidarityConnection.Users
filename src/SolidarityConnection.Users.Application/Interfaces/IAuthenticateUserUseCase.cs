using SolidarityConnection.Users.Application.DTOs;

namespace SolidarityConnection.Users.Application.Interfaces;

public interface IAuthenticateUserUseCase
{
    Task<AuthTokenResponse> ExecuteAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
