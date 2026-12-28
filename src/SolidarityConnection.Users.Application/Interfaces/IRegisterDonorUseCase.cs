using SolidarityConnection.Users.Application.DTOs;

namespace SolidarityConnection.Users.Application.Interfaces;

public interface IRegisterDonorUseCase
{
    Task<UserResponse> ExecuteAsync(RegisterDonorRequest request, CancellationToken cancellationToken = default);
}
