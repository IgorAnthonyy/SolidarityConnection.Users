using SolidarityConnection.Users.Application.DTOs;
using SolidarityConnection.Users.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SolidarityConnection.Users.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(
    IRegisterDonorUseCase registerDonorUseCase,
    IAuthenticateUserUseCase authenticateUserUseCase) : ControllerBase
{
    /// <summary>
    /// Cadastro público de um novo Doador (persiste perfil com hash BCrypt no PostgreSQL e provisiona no Keycloak).
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterAsync(
        [FromBody] RegisterDonorRequest request,
        CancellationToken cancellationToken)
    {
        var user = await registerDonorUseCase.ExecuteAsync(request, cancellationToken);
        return Created($"/api/v1/users/{user.Id}", user);
    }

    /// <summary>
    /// Autentica um usuário (Doador ou GestorONG) no Keycloak e retorna o token JWT.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> LoginAsync(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var token = await authenticateUserUseCase.ExecuteAsync(request, cancellationToken);
        return Ok(token);
    }
}
