using SolidarityConnection.Users.Application.DTOs;

namespace SolidarityConnection.Users.Application.Interfaces;

public interface IListUsersUseCase
{
    Task<IReadOnlyList<UserResponse>> ExecuteAsync(CancellationToken cancellationToken = default);
}
