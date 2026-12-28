using SolidarityConnection.Users.Application.DTOs;
using SolidarityConnection.Users.Application.Interfaces;
using SolidarityConnection.Users.Domain.Interfaces;

namespace SolidarityConnection.Users.Application.UseCases.ListUsers;

public sealed class ListUsersUseCase(IUserRepository userRepository) : IListUsersUseCase
{
    public async Task<IReadOnlyList<UserResponse>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var users = await userRepository.ListAllAsync(cancellationToken);

        return users
            .Select(u => new UserResponse(
                u.Id,
                u.FullName.Value,
                u.Email.Value,
                u.Cpf.Formatted,
                u.Role.ToString(),
                u.CreatedAt))
            .ToList();
    }
}
