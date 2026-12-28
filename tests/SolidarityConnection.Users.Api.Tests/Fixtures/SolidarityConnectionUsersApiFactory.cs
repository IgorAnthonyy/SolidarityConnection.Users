using SolidarityConnection.Users.Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;

namespace SolidarityConnection.Users.Api.Tests.Fixtures;

public sealed class SolidarityConnectionUsersApiFactory : WebApplicationFactory<Program>
{
    public IRegisterDonorUseCase RegisterDonorUseCase { get; } = Substitute.For<IRegisterDonorUseCase>();
    public IAuthenticateUserUseCase AuthenticateUserUseCase { get; } = Substitute.For<IAuthenticateUserUseCase>();
    public IGetUserProfileUseCase GetUserProfileUseCase { get; } = Substitute.For<IGetUserProfileUseCase>();
    public IListUsersUseCase ListUsersUseCase { get; } = Substitute.For<IListUsersUseCase>();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IRegisterDonorUseCase>();
            services.RemoveAll<IAuthenticateUserUseCase>();
            services.RemoveAll<IGetUserProfileUseCase>();
            services.RemoveAll<IListUsersUseCase>();

            services.AddSingleton(RegisterDonorUseCase);
            services.AddSingleton(AuthenticateUserUseCase);
            services.AddSingleton(GetUserProfileUseCase);
            services.AddSingleton(ListUsersUseCase);

            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                    options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });
        });
    }
}
