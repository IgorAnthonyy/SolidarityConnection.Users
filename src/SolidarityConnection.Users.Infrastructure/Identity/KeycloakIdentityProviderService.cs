using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using SolidarityConnection.Users.Application.DTOs;
using SolidarityConnection.Users.Application.Exceptions;
using SolidarityConnection.Users.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace SolidarityConnection.Users.Infrastructure.Identity;

public sealed class KeycloakIdentityProviderService(
    HttpClient httpClient,
    IOptions<KeycloakOptions> options) : IIdentityProviderService
{
    private readonly KeycloakOptions _options = options.Value;

    public async Task<string> CreateUserAsync(CreateIdentityUserRequest request, CancellationToken cancellationToken = default)
    {
        var adminToken = await GetServiceAccountTokenAsync(cancellationToken);
        var (firstName, lastName) = SplitFullName(request.FullName);

        var payload = new
        {
            username = request.Email,
            email = request.Email,
            firstName,
            lastName,
            enabled = true,
            emailVerified = true,
            credentials = new[]
            {
                new
                {
                    type = "password",
                    value = request.Password,
                    temporary = false
                }
            }
        };

        using var createMessage = new HttpRequestMessage(HttpMethod.Post, $"{_options.AdminRealmBaseUrl}/users")
        {
            Content = JsonContent.Create(payload)
        };
        createMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        using var createResponse = await httpClient.SendAsync(createMessage, cancellationToken);

        if (createResponse.StatusCode == HttpStatusCode.Conflict)
            throw new ConflictException("Já existe um usuário cadastrado com este e-mail no provedor de identidade.");

        createResponse.EnsureSuccessStatusCode();

        var location = createResponse.Headers.Location?.ToString()
            ?? throw new InvalidOperationException("Keycloak não retornou o cabeçalho Location ao criar usuário.");

        var keycloakUserId = location.TrimEnd('/').Split('/').Last();

        try
        {
            await AssignRealmRoleAsync(adminToken, keycloakUserId, request.Role, cancellationToken);
        }
        catch
        {
            await DeleteUserAsync(keycloakUserId, CancellationToken.None);
            throw;
        }

        return keycloakUserId;
    }

    public async Task DeleteUserAsync(string keycloakUserId, CancellationToken cancellationToken = default)
    {
        var adminToken = await GetServiceAccountTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(HttpMethod.Delete, $"{_options.AdminRealmBaseUrl}/users/{keycloakUserId}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (response.StatusCode != HttpStatusCode.NotFound)
            response.EnsureSuccessStatusCode();
    }

    public async Task<AuthTokenResponse> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
            ["username"] = email,
            ["password"] = password
        };

        using var response = await httpClient.PostAsync(_options.TokenEndpoint, new FormUrlEncodedContent(form), cancellationToken);

        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.BadRequest)
            throw new UnauthorizedException("E-mail ou senha inválidos.");

        response.EnsureSuccessStatusCode();

        var tokenPayload = await response.Content.ReadFromJsonAsync<KeycloakTokenPayload>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("Resposta de token inválida do Keycloak.");

        return new AuthTokenResponse(
            tokenPayload.AccessToken,
            tokenPayload.RefreshToken ?? string.Empty,
            tokenPayload.ExpiresIn,
            tokenPayload.TokenType ?? "Bearer");
    }

    private async Task<string> GetServiceAccountTokenAsync(CancellationToken cancellationToken)
    {
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret
        };

        using var response = await httpClient.PostAsync(_options.TokenEndpoint, new FormUrlEncodedContent(form), cancellationToken);
        response.EnsureSuccessStatusCode();

        var tokenPayload = await response.Content.ReadFromJsonAsync<KeycloakTokenPayload>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("Não foi possível obter o token administrativo do Keycloak.");

        return tokenPayload.AccessToken;
    }

    private async Task AssignRealmRoleAsync(string adminToken, string keycloakUserId, string roleName, CancellationToken cancellationToken)
    {
        using var getRoleRequest = new HttpRequestMessage(HttpMethod.Get, $"{_options.AdminRealmBaseUrl}/roles/{roleName}");
        getRoleRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        using var roleResponse = await httpClient.SendAsync(getRoleRequest, cancellationToken);
        roleResponse.EnsureSuccessStatusCode();

        var roleJson = await roleResponse.Content.ReadAsStringAsync(cancellationToken);
        using var roleDoc = JsonDocument.Parse(roleJson);

        var roleMapping = new[]
        {
            new
            {
                id = roleDoc.RootElement.GetProperty("id").GetString(),
                name = roleDoc.RootElement.GetProperty("name").GetString()
            }
        };

        using var assignRequest = new HttpRequestMessage(
            HttpMethod.Post,
            $"{_options.AdminRealmBaseUrl}/users/{keycloakUserId}/role-mappings/realm")
        {
            Content = JsonContent.Create(roleMapping)
        };
        assignRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        using var assignResponse = await httpClient.SendAsync(assignRequest, cancellationToken);
        assignResponse.EnsureSuccessStatusCode();
    }

    private static (string FirstName, string LastName) SplitFullName(string fullName)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length == 1
            ? (parts[0], parts[0])
            : (parts[0], string.Join(' ', parts.Skip(1)));
    }

    private sealed record KeycloakTokenPayload(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("refresh_token")] string? RefreshToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn,
        [property: JsonPropertyName("token_type")] string? TokenType);
}
