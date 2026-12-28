using SolidarityConnection.Users.Application.DTOs;
using SolidarityConnection.Users.Application.Interfaces;
using SolidarityConnection.Users.Domain.Exceptions;
using SolidarityConnection.Users.Domain.ValueObjects;

namespace SolidarityConnection.Users.Application.UseCases.AuthenticateUser;

public sealed class AuthenticateUserUseCase(
    IIdentityProviderService identityProvider) : IAuthenticateUserUseCase
{
    public async Task<AuthTokenResponse> ExecuteAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var email = Email.Create(request.Email);

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new DomainException("Senha é obrigatória.");

        return await identityProvider.AuthenticateAsync(email.Value, request.Password, cancellationToken);
    }
}
