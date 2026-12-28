using System.Security.Claims;
using SolidarityConnection.Users.Application.DTOs;
using SolidarityConnection.Users.Application.Interfaces;
using SolidarityConnection.Users.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SolidarityConnection.Users.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize]
public sealed class UsersController(
    IGetUserProfileUseCase getUserProfileUseCase,
    IListUsersUseCase listUsersUseCase) : ControllerBase
{
    /// <summary>
    /// Retorna os dados do perfil do usuário autenticado.
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMeAsync(CancellationToken cancellationToken)
    {
        var keycloakUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(keycloakUserId))
            return Unauthorized();

        var profile = await getUserProfileUseCase.ExecuteAsync(keycloakUserId, cancellationToken);
        return Ok(profile);
    }

    /// <summary>
    /// Lista todos os usuários cadastrados (acesso exclusivo para GestorONG).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = nameof(UserRole.GestorONG))]
    [ProducesResponseType(typeof(IReadOnlyList<UserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ListAllAsync(CancellationToken cancellationToken)
    {
        var users = await listUsersUseCase.ExecuteAsync(cancellationToken);
        return Ok(users);
    }
}
