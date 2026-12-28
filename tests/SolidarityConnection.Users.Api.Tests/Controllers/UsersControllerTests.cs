using System.Net;
using SolidarityConnection.Users.Api.Tests.Fixtures;
using SolidarityConnection.Users.Application.DTOs;
using NSubstitute;

namespace SolidarityConnection.Users.Api.Tests.Controllers;

public sealed class UsersControllerTests(SolidarityConnectionUsersApiFactory factory)
    : IClassFixture<SolidarityConnectionUsersApiFactory>
{
    [Fact]
    public async Task ListUsers_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ListUsers_AsDoadorRole_ShouldReturnForbidden()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.RoleHeader, "Doador");

        var response = await client.GetAsync("/api/v1/users");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task ListUsers_AsGestorOngRole_ShouldReturnOk()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.RoleHeader, "GestorONG");

        factory.ListUsersUseCase
            .ExecuteAsync(Arg.Any<CancellationToken>())
            .Returns([new UserResponse(Guid.NewGuid(), "Ana", "ana@example.com", "529.982.247-25", "Doador", DateTimeOffset.UtcNow)]);

        var response = await client.GetAsync("/api/v1/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
