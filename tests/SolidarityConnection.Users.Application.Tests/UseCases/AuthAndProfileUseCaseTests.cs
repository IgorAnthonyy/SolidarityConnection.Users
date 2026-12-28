using SolidarityConnection.Users.Application.DTOs;
using SolidarityConnection.Users.Application.Exceptions;
using SolidarityConnection.Users.Application.Interfaces;
using SolidarityConnection.Users.Application.UseCases.AuthenticateUser;
using SolidarityConnection.Users.Application.UseCases.GetUserProfile;
using SolidarityConnection.Users.Application.UseCases.ListUsers;
using SolidarityConnection.Users.Domain.Entities;
using SolidarityConnection.Users.Domain.Exceptions;
using SolidarityConnection.Users.Domain.Interfaces;
using SolidarityConnection.Users.Domain.ValueObjects;
using NSubstitute;

namespace SolidarityConnection.Users.Application.Tests.UseCases;

public sealed class AuthAndProfileUseCaseTests
{
    [Fact]
    public async Task Authenticate_WithValidCredentials_ShouldReturnTokenFromIdentityProvider()
    {
        var idp = Substitute.For<IIdentityProviderService>();
        var expected = new AuthTokenResponse("jwt-access", "jwt-refresh", 300, "Bearer");
        idp.AuthenticateAsync("maria@example.com", "Senha@123", Arg.Any<CancellationToken>()).Returns(expected);

        var sut = new AuthenticateUserUseCase(idp);
        var result = await sut.ExecuteAsync(new LoginRequest("Maria@Example.com", "Senha@123"));

        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task Authenticate_WithEmptyPassword_ShouldThrowDomainException()
    {
        var idp = Substitute.For<IIdentityProviderService>();
        var sut = new AuthenticateUserUseCase(idp);

        await Assert.ThrowsAsync<DomainException>(() => sut.ExecuteAsync(new LoginRequest("maria@example.com", "")));
    }

    [Fact]
    public async Task GetProfile_WhenUserNotFound_ShouldThrowNotFoundException()
    {
        var repo = Substitute.For<IUserRepository>();
        repo.GetByKeycloakIdAsync("kc-unknown", Arg.Any<CancellationToken>()).Returns((User?)null);

        var sut = new GetUserProfileUseCase(repo);

        await Assert.ThrowsAsync<NotFoundException>(() => sut.ExecuteAsync("kc-unknown"));
    }

    [Fact]
    public async Task ListUsers_ShouldReturnMappedUserResponses()
    {
        var repo = Substitute.For<IUserRepository>();
        var user = User.CreateDonor(
            FullName.Create("João Doador"),
            Email.Create("joao@example.com"),
            Cpf.Create("52998224725"),
            PasswordHash.Create("$2a$11$hash"),
            "kc-1");
        repo.ListAllAsync(Arg.Any<CancellationToken>()).Returns([user]);

        var sut = new ListUsersUseCase(repo);
        var list = await sut.ExecuteAsync();

        Assert.Single(list);
        Assert.Equal("joao@example.com", list[0].Email);
        Assert.Equal("Doador", list[0].Role);
    }
}
