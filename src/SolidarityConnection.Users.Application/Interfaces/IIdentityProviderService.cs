using SolidarityConnection.Users.Application.DTOs;

namespace SolidarityConnection.Users.Application.Interfaces;

public interface IIdentityProviderService
{
    Task<string> CreateUserAsync(CreateIdentityUserRequest request, CancellationToken cancellationToken = default);
    Task DeleteUserAsync(string keycloakUserId, CancellationToken cancellationToken = default);
    Task<AuthTokenResponse> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default);
}
