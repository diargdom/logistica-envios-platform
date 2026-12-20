using InterRapidisimo.Logistica.Aplicacion.Ports.Out;
using InterRapidisimo.Logistica.Dominio.Entities;
using InterRapidisimo.Logistica.Dominio.Exceptions;
using InterRapidisimo.Logistica.Infraestructura.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace InterRapidisimo.Logistica.Infraestructura.Repositories;

public sealed class UsuarioRepository(LogisticaDbContext dbContext) : IUsuarioRepository
{
    public Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default)
    {
        string normalizado = nombreUsuario.Trim().ToLowerInvariant();
        return dbContext.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.NombreUsuario == normalizado, ct);
    }
}

public sealed class CiudadRepository(LogisticaDbContext dbContext) : ICiudadRepository
{
    public async Task<IReadOnlyList<Ciudad>> ObtenerTodasAsync(CancellationToken ct = default)
        => await dbContext.Ciudades
            .AsNoTracking()
            .OrderBy(c => c.Nombre)
            .ToListAsync(ct);

    public Task<Ciudad?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
        => dbContext.Ciudades
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct);
}

public sealed class ConfiguracionTarifariaRepository(LogisticaDbContext dbContext) : IConfiguracionTarifariaRepository
{
    public async Task<ConfiguracionTarifaria> ObtenerActualAsync(CancellationToken ct = default)
    {
        Dictionary<string, decimal> parametros = await dbContext.ParametrosNegocio
            .AsNoTracking()
            .ToDictionaryAsync(p => p.Clave, p => p.Valor, StringComparer.OrdinalIgnoreCase, ct);

        List<RangoValorDeclarado> rangos = await dbContext.RangosValorDeclarado
            .AsNoTracking()
            .OrderBy(r => r.ValorMaximoInclusivo)
            .ToListAsync(ct);

        decimal ObtenerParametro(string clave)
            => parametros.TryGetValue(clave, out decimal valor)
                ? valor
                : throw new ReglaNegocioException(
                    "PARAMETRO_NO_CONFIGURADO",
                    $"El parámetro de negocio '{clave}' no se encuentra registrado en la base de datos.");

        return new ConfiguracionTarifaria(
            tarifaBase: ObtenerParametro(ClavesParametroNegocio.TarifaBase),
            pesoBaseKg: ObtenerParametro(ClavesParametroNegocio.PesoBaseKg),
            valorKgAdicional: ObtenerParametro(ClavesParametroNegocio.ValorKgAdicional),
            valorDeclaradoMaximo: ObtenerParametro(ClavesParametroNegocio.ValorDeclaradoMaximo),
            limiteVolumetricoM3: ObtenerParametro(ClavesParametroNegocio.LimiteVolumetricoM3),
            porcentajeIva: ObtenerParametro(ClavesParametroNegocio.PorcentajeIva),
            rangosValorDeclarado: rangos);
    }

    public Task<ParametroNegocio?> ObtenerParametroPorClaveAsync(string clave, CancellationToken ct = default)
        => dbContext.ParametrosNegocio
            .FirstOrDefaultAsync(p => p.Clave == clave, ct);

    public async Task ActualizarParametroAsync(ParametroNegocio parametro, CancellationToken ct = default)
    {
        dbContext.ParametrosNegocio.Update(parametro);
        await dbContext.SaveChangesAsync(ct);
    }
}

public sealed class EnvioRepository(LogisticaDbContext dbContext) : IEnvioRepository
{
    public async Task<Envio> RegistrarAsync(Envio envio, CancellationToken ct = default)
    {
        dbContext.Envios.Add(envio);
        await dbContext.SaveChangesAsync(ct);
        return envio;
    }

    public Task<Envio?> ObtenerPorNumeroRemesaAsync(long numeroRemesa, CancellationToken ct = default)
        => dbContext.Envios
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.NumeroRemesa == numeroRemesa, ct);
}
