using InterRapidisimo.Logistica.Aplicacion.DTOs;
using InterRapidisimo.Logistica.Aplicacion.Ports.In;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InterRapidisimo.Logistica.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class ReportesController(IObtenerReporteVentasUseCase obtenerReporteVentasUseCase) : ControllerBase
{
    /// <summary>
    /// Retorna el listado tabular de ventas registradas (consulta optimizada vía Dapper).
    /// </summary>
    [HttpGet("ventas")]
    [ProducesResponseType(typeof(IReadOnlyList<ReporteVentaItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<ReporteVentaItemDto>>> ObtenerReporteVentas(CancellationToken ct)
    {
        IReadOnlyList<ReporteVentaItemDto> ventas = await obtenerReporteVentasUseCase.EjecutarAsync(ct);
        return Ok(ventas);
    }
}
