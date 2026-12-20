using System.Data;
using Dapper;
using InterRapidisimo.Logistica.Aplicacion.DTOs;
using InterRapidisimo.Logistica.Aplicacion.Ports.Out;
using InterRapidisimo.Logistica.Infraestructura.Persistence.Contexts;

namespace InterRapidisimo.Logistica.Infraestructura.Repositories;

/// <summary>
/// Adaptador de lectura optimizado con Dapper (CQRS ligero) para el Grid de Reporte de Ventas (HU-05).
/// </summary>
public sealed class ReporteVentasDapperRepository(ISqlConnectionFactory connectionFactory) : IReporteVentasQuery
{
    private const string SqlReporteVentas = """
        SELECT
            Id,
            NumeroRemesa,
            FechaRegistroUtc,
            RemitenteCiudadNombre    AS OrigenCiudad,
            RemitenteDireccion       AS OrigenDireccion,
            DestinatarioCiudadNombre AS DestinoCiudad,
            DestinatarioDireccion    AS DestinoDireccion,
            PesoKg,
            ValorDeclarado,
            TotalPagar
        FROM dbo.Envios
        ORDER BY FechaRegistroUtc DESC, NumeroRemesa DESC;
        """;

    public async Task<IReadOnlyList<ReporteVentaItemDto>> ListarVentasAsync(CancellationToken ct = default)
    {
        using IDbConnection connection = connectionFactory.CrearConexion();
        CommandDefinition command = new CommandDefinition(SqlReporteVentas, cancellationToken: ct);
        IEnumerable<ReporteVentaItemDto> items = await connection.QueryAsync<ReporteVentaItemDto>(command);
        return items
            .Select(item => item with
            {
                FechaRegistroUtc = DateTime.SpecifyKind(item.FechaRegistroUtc, DateTimeKind.Utc)
            })
            .ToList();
    }
}
