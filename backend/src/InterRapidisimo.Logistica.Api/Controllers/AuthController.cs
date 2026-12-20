using InterRapidisimo.Logistica.Aplicacion.DTOs;
using InterRapidisimo.Logistica.Aplicacion.Ports.In;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InterRapidisimo.Logistica.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(IAutenticarUsuarioUseCase autenticarUsuarioUseCase) : ControllerBase
{
    /// <summary>
    /// Autentica un operador logístico y retorna un JWT firmado.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponseDto>> Login(
        [FromBody] LoginRequestDto request,
        CancellationToken ct)
    {
        LoginResponseDto response = await autenticarUsuarioUseCase.EjecutarAsync(request, ct);
        return Ok(response);
    }
}
