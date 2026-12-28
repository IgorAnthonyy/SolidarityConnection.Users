using SolidarityConnection.Users.Application.DTOs;
using SolidarityConnection.Users.Application.Exceptions;
using SolidarityConnection.Users.Application.Interfaces;
using SolidarityConnection.Users.Application.UseCases.RegisterDonor;
using SolidarityConnection.Users.Domain.Entities;
using SolidarityConnection.Users.Domain.Exceptions;
using SolidarityConnection.Users.Domain.Interfaces;
using SolidarityConnection.Users.Domain.ValueObjects;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace SolidarityConnection.Users.Application.Tests.UseCases;

public sealed class RegisterDonorUseCaseTests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly IIdentityProviderService _identityProvider = Substitute.For<IIdentityProviderService>();
    private readonly RegisterDonorUseCase _sut;

    public RegisterDonorUseCaseTests()
    {
        _sut = new RegisterDonorUseCase(_userRepository, _passwordHasher, _identityProvider);
    }

    [Fact]
    public async Task ExecuteAsync_WithValidRequest_ShouldHashPasswordProvisionKeycloakAndPersistUser()
    {
        var request = new RegisterDonorRequest("Maria Silva", "Maria@Example.com", "529.982.247-25", "SenhaForte@123");

        _userRepository.ExistsByEmailAsync(Arg.Any<Email>(), Arg.Any<CancellationToken>()).Returns(false);
        _userRepository.ExistsByCpfAsync(Arg.Any<Cpf>(), Arg.Any<CancellationToken>()).Returns(false);
        _passwordHasher.Hash(request.Password).Returns("$2a$11$hashedpasswordvalue");
        _identityProvider.CreateUserAsync(Arg.Any<CreateIdentityUserRequest>(), Arg.Any<CancellationToken>())
            .Returns("kc-uuid-001");

        var response = await _sut.ExecuteAsync(request);

        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal("Maria Silva", response.FullName);
        Assert.Equal("maria@example.com", response.Email);
        Assert.Equal("529.982.247-25", response.Cpf);
        Assert.Equal("Doador", response.Role);

        await _identityProvider.Received(1).CreateUserAsync(
            Arg.Is<CreateIdentityUserRequest>(r =>
                r.Email == "maria@example.com" &&
                r.Role == "Doador" &&
                r.FullName == "Maria Silva"),
            Arg.Any<CancellationToken>());

        await _userRepository.Received(1).AddAsync(
            Arg.Is<User>(u =>
                u.KeycloakUserId == "kc-uuid-001" &&
                u.PasswordHash.Value == "$2a$11$hashedpasswordvalue"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteAsync_WhenEmailAlreadyExists_ShouldThrowConflictAndNotCallKeycloak()
    {
        var request = new RegisterDonorRequest("Maria Silva", "maria@example.com", "52998224725", "SenhaForte@123");
        _userRepository.ExistsByEmailAsync(Arg.Any<Email>(), Arg.Any<CancellationToken>()).Returns(true);

        await Assert.ThrowsAsync<ConflictException>(() => _sut.ExecuteAsync(request));

        await _identityProvider.DidNotReceive().CreateUserAsync(Arg.Any<CreateIdentityUserRequest>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteAsync_WhenCpfAlreadyExists_ShouldThrowConflictAndNotCallKeycloak()
    {
        var request = new RegisterDonorRequest("Maria Silva", "maria@example.com", "52998224725", "SenhaForte@123");
        _userRepository.ExistsByEmailAsync(Arg.Any<Email>(), Arg.Any<CancellationToken>()).Returns(false);
        _userRepository.ExistsByCpfAsync(Arg.Any<Cpf>(), Arg.Any<CancellationToken>()).Returns(true);

        await Assert.ThrowsAsync<ConflictException>(() => _sut.ExecuteAsync(request));

        await _identityProvider.DidNotReceive().CreateUserAsync(Arg.Any<CreateIdentityUserRequest>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteAsync_WithShortPassword_ShouldThrowDomainException()
    {
        var request = new RegisterDonorRequest("Maria Silva", "maria@example.com", "52998224725", "1234567");

        await Assert.ThrowsAsync<DomainException>(() => _sut.ExecuteAsync(request));
    }

    [Fact]
    public async Task ExecuteAsync_WhenPersistenceFails_ShouldCompensateDeletingUserInKeycloak()
    {
        var request = new RegisterDonorRequest("Maria Silva", "maria@example.com", "52998224725", "SenhaForte@123");

        _userRepository.ExistsByEmailAsync(Arg.Any<Email>(), Arg.Any<CancellationToken>()).Returns(false);
        _userRepository.ExistsByCpfAsync(Arg.Any<Cpf>(), Arg.Any<CancellationToken>()).Returns(false);
        _passwordHasher.Hash(request.Password).Returns("$2a$11$hashed");
        _identityProvider.CreateUserAsync(Arg.Any<CreateIdentityUserRequest>(), Arg.Any<CancellationToken>())
            .Returns("kc-rollback-999");
        _userRepository.AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("DB unavailable"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecuteAsync(request));

        await _identityProvider.Received(1).DeleteUserAsync("kc-rollback-999", Arg.Any<CancellationToken>());
    }
}
