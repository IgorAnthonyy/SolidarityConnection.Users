namespace SolidarityConnection.Users.Infrastructure.Identity;

public sealed class KeycloakOptions
{
    public const string SectionName = "Keycloak";

    public string BaseUrl { get; set; } = "http://localhost:8080";
    public string Realm { get; set; } = "solidarity-connection";
    public string ClientId { get; set; } = "solidarity-connection-users-api";
    public string ClientSecret { get; set; } = string.Empty;
    public bool RequireHttpsMetadata { get; set; } = false;

    public string Authority => $"{BaseUrl.TrimEnd('/')}/realms/{Realm}";
    public string TokenEndpoint => $"{Authority}/protocol/openid-connect/token";
    public string AdminRealmBaseUrl => $"{BaseUrl.TrimEnd('/')}/admin/realms/{Realm}";
}
