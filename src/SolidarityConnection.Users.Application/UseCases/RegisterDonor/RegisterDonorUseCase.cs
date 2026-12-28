using SolidarityConnection.Users.Application.DTOs;
using SolidarityConnection.Users.Application.Exceptions;
using SolidarityConnection.Users.Application.Interfaces;
using SolidarityConnection.Users.Domain.Entities;
using SolidarityConnection.Users.Domain.Enums;
using SolidarityConnection.Users.Domain.Exceptions;
using SolidarityConnection.Users.Domain.Interfaces;
using SolidarityConnection.Users.Domain.ValueObjects;

namespace SolidarityConnection.Users.Application.UseCases.RegisterDonor;

public sealed class RegisterDonorUseCase(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IIdentityProviderService identityProvider) : IRegisterDonorUseCase
{
    private const int MinPasswordLength = 8;

    public async Task<UserResponse> ExecuteAsync(RegisterDonorRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < MinPasswordLength)
            throw new DomainException($"A senha deve conter pelo menos {MinPasswordLength} caracteres.");

        var fullName = FullName.Create(request.FullName);
        var email = Email.Create(request.Email);
        var cpf = Cpf.Create(request.Cpf);

        if (await userRepository.ExistsByEmailAsync(email, cancellationToken))
            throw new ConflictException("Já existe um usuário cadastrado com este e-mail.");

        if (await userRepository.ExistsByCpfAsync(cpf, cancellationToken))
            throw new ConflictException("Já existe um usuário cadastrado com este CPF.");

        var passwordHash = PasswordHash.Create(passwordHasher.Hash(request.Password));

        var keycloakUserId = await identityProvider.CreateUserAsync(
            new CreateIdentityUserRequest(fullName.Value, email.Value, request.Password, nameof(UserRole.Doador)),
            cancellationToken);

        var user = User.CreateDonor(fullName, email, cpf, passwordHash, keycloakUserId);

        try
        {
            await userRepository.AddAsync(user, cancellationToken);
        }
        catch
        {
            await identityProvider.DeleteUserAsync(keycloakUserId, CancellationToken.None);
            throw;
        }

        return new UserResponse(
            user.Id,
            user.FullName.Value,
            user.Email.Value,
            user.Cpf.Formatted,
            user.Role.ToString(),
            user.CreatedAt);
    }
}
