using System.Security.Claims;
using InterRapidisimo.Logistica.Aplicacion.DTOs;
using InterRapidisimo.Logistica.Aplicacion.Ports.In;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InterRapidisimo.Logistica.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class EnviosController(
    IRegistrarEnvioUseCase registrarEnvioUseCase,
    IObtenerEnvioPorRemesaUseCase obtenerEnvioPorRemesaUseCase) : ControllerBase
{
    /// <summary>
    /// Registra un nuevo envío, recalcula la liquidación en Dominio y asigna el número de remesa consecutivo desde BD.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(EnvioDetalleDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EnvioDetalleDto>> Registrar(
        [FromBody] RegistrarEnvioRequestDto request,
        CancellationToken ct)
    {
        string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        string? userNameClaim = User.FindFirstValue(ClaimTypes.Name);

        if (!Guid.TryParse(userIdClaim, out Guid usuarioId) || string.IsNullOrWhiteSpace(userNameClaim))
        {
            throw new UnauthorizedAccessException("El token JWT no contiene los claims de identidad requeridos.");
        }

        EnvioDetalleDto resultado = await registrarEnvioUseCase.EjecutarAsync(request, usuarioId, userNameClaim, ct);
        return CreatedAtAction(nameof(ObtenerPorRemesa), new { numeroRemesa = resultado.NumeroRemesa }, resultado);
    }

    /// <summary>
    /// Consulta el detalle completo de un envío por número de remesa para impresión/reimpresión de Guía y Factura.
    /// </summary>
    [HttpGet("{numeroRemesa:long}")]
    [ProducesResponseType(typeof(EnvioDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EnvioDetalleDto>> ObtenerPorRemesa(
        long numeroRemesa,
        CancellationToken ct)
    {
        EnvioDetalleDto detalle = await obtenerEnvioPorRemesaUseCase.EjecutarAsync(numeroRemesa, ct);
        return Ok(detalle);
    }
}
