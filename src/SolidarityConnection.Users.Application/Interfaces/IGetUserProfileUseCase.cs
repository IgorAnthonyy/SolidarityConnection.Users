using SolidarityConnection.Users.Application.DTOs;

namespace SolidarityConnection.Users.Application.Interfaces;

public interface IGetUserProfileUseCase
{
    Task<UserResponse> ExecuteAsync(string keycloakUserId, CancellationToken cancellationToken = default);
}
