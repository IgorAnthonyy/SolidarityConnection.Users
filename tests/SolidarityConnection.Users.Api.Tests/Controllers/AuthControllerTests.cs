using System.Net;
using System.Net.Http.Json;
using SolidarityConnection.Users.Api.Tests.Fixtures;
using SolidarityConnection.Users.Application.DTOs;
using SolidarityConnection.Users.Domain.Exceptions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace SolidarityConnection.Users.Api.Tests.Controllers;

public sealed class AuthControllerTests(SolidarityConnectionUsersApiFactory factory)
    : IClassFixture<SolidarityConnectionUsersApiFactory>
{
    [Fact]
    public async Task Register_WithValidPayload_ShouldReturnCreated()
    {
        var client = factory.CreateClient();
        var request = new RegisterDonorRequest("Maria Silva", "maria@example.com", "52998224725", "Senha@123");
        var expected = new UserResponse(Guid.NewGuid(), "Maria Silva", "maria@example.com", "529.982.247-25", "Doador", DateTimeOffset.UtcNow);

        factory.RegisterDonorUseCase
            .ExecuteAsync(Arg.Any<RegisterDonorRequest>(), Arg.Any<CancellationToken>())
            .Returns(expected);

        var response = await client.PostAsJsonAsync("/api/v1/auth/register", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<UserResponse>();
        Assert.NotNull(body);
        Assert.Equal("maria@example.com", body.Email);
    }

    [Fact]
    public async Task Register_WhenDomainValidationFails_ShouldReturnBadRequest()
    {
        var client = factory.CreateClient();
        var request = new RegisterDonorRequest("Maria", "maria@example.com", "00000000000", "Senha@123");

        factory.RegisterDonorUseCase
            .ExecuteAsync(Arg.Any<RegisterDonorRequest>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new DomainException("CPF inválido."));

        var response = await client.PostAsJsonAsync("/api/v1/auth/register", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
