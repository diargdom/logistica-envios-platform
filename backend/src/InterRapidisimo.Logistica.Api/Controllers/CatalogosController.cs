using InterRapidisimo.Logistica.Aplicacion.DTOs;
using InterRapidisimo.Logistica.Aplicacion.Ports.In;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InterRapidisimo.Logistica.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class CatalogosController(
    IObtenerCiudadesUseCase obtenerCiudadesUseCase,
    IObtenerConfiguracionTarifariaUseCase obtenerConfiguracionUseCase,
    IActualizarParametroNegocioUseCase actualizarParametroUseCase) : ControllerBase
{
    /// <summary>
    /// Retorna el catálogo de ciudades capitales de Colombia parametrizado en base de datos.
    /// </summary>
    [HttpGet("ciudades")]
    [ProducesResponseType(typeof(IReadOnlyList<CiudadDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<CiudadDto>>> ObtenerCiudades(CancellationToken ct)
    {
        IReadOnlyList<CiudadDto> ciudades = await obtenerCiudadesUseCase.EjecutarAsync(ct);
        return Ok(ciudades);
    }

    /// <summary>
    /// Retorna las tarifas, límites, IVA y rangos de valor declarado vigentes en base de datos.
    /// </summary>
    [HttpGet("configuracion-tarifaria")]
    [ProducesResponseType(typeof(ConfiguracionTarifariaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ConfiguracionTarifariaDto>> ObtenerConfiguracionTarifaria(CancellationToken ct)
    {
        ConfiguracionTarifariaDto configuracion = await obtenerConfiguracionUseCase.EjecutarAsync(ct);
        return Ok(configuracion);
    }

    /// <summary>
    /// Actualiza parcialmente el valor de un parámetro tarifario en base de datos sin recompilar.
    /// </summary>
    [HttpPatch("parametros/{clave}")]
    [ProducesResponseType(typeof(ParametroNegocioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ParametroNegocioDto>> ActualizarParametro(
        string clave,
        [FromBody] ActualizarParametroRequestDto request,
        CancellationToken ct)
    {
        ParametroNegocioDto actualizado = await actualizarParametroUseCase.EjecutarAsync(clave, request, ct);
        return Ok(actualizado);
    }
}
