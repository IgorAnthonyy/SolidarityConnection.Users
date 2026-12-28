using SolidarityConnection.Users.Application.Interfaces;
using SolidarityConnection.Users.Application.UseCases.AuthenticateUser;
using SolidarityConnection.Users.Application.UseCases.GetUserProfile;
using SolidarityConnection.Users.Application.UseCases.ListUsers;
using SolidarityConnection.Users.Application.UseCases.RegisterDonor;
using SolidarityConnection.Users.Domain.Interfaces;
using SolidarityConnection.Users.Infrastructure.Identity;
using SolidarityConnection.Users.Infrastructure.Persistence;
using SolidarityConnection.Users.Infrastructure.Persistence.Repositories;
using SolidarityConnection.Users.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SolidarityConnection.Users.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddUsersInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

        services.AddDbContext<UsersDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.Configure<KeycloakOptions>(configuration.GetSection(KeycloakOptions.SectionName));
        services.AddHttpClient<IIdentityProviderService, KeycloakIdentityProviderService>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

        services.AddScoped<IRegisterDonorUseCase, RegisterDonorUseCase>();
        services.AddScoped<IAuthenticateUserUseCase, AuthenticateUserUseCase>();
        services.AddScoped<IGetUserProfileUseCase, GetUserProfileUseCase>();
        services.AddScoped<IListUsersUseCase, ListUsersUseCase>();

        return services;
    }
}
