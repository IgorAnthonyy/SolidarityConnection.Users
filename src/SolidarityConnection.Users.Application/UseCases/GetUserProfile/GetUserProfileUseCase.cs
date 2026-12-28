using SolidarityConnection.Users.Application.DTOs;
using SolidarityConnection.Users.Application.Exceptions;
using SolidarityConnection.Users.Application.Interfaces;
using SolidarityConnection.Users.Domain.Interfaces;

namespace SolidarityConnection.Users.Application.UseCases.GetUserProfile;

public sealed class GetUserProfileUseCase(IUserRepository userRepository) : IGetUserProfileUseCase
{
    public async Task<UserResponse> ExecuteAsync(string keycloakUserId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByKeycloakIdAsync(keycloakUserId, cancellationToken)
            ?? throw new NotFoundException("Perfil de usuário não encontrado.");

        return new UserResponse(
            user.Id,
            user.FullName.Value,
            user.Email.Value,
            user.Cpf.Formatted,
            user.Role.ToString(),
            user.CreatedAt);
    }
}
