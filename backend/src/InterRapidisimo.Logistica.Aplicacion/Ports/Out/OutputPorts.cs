using InterRapidisimo.Logistica.Aplicacion.DTOs;
using InterRapidisimo.Logistica.Dominio.Entities;

namespace InterRapidisimo.Logistica.Aplicacion.Ports.Out;

public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default);
}

public interface ICiudadRepository
{
    Task<IReadOnlyList<Ciudad>> ObtenerTodasAsync(CancellationToken ct = default);
    Task<Ciudad?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
}

public interface IConfiguracionTarifariaRepository
{
    Task<ConfiguracionTarifaria> ObtenerActualAsync(CancellationToken ct = default);
    Task<ParametroNegocio?> ObtenerParametroPorClaveAsync(string clave, CancellationToken ct = default);
    Task ActualizarParametroAsync(ParametroNegocio parametro, CancellationToken ct = default);
}

public interface IEnvioRepository
{
    Task<Envio> RegistrarAsync(Envio envio, CancellationToken ct = default);
    Task<Envio?> ObtenerPorNumeroRemesaAsync(long numeroRemesa, CancellationToken ct = default);
}

public interface IReporteVentasQuery
{
    Task<IReadOnlyList<ReporteVentaItemDto>> ListarVentasAsync(CancellationToken ct = default);
}

public interface IPasswordHasher
{
    string Hash(string plainPassword);
    bool Verify(string plainPassword, string passwordHash);
}

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiraUtc) GenerarToken(Usuario usuario);
}

public interface IDataSeeder
{
    Task SeedAsync(CancellationToken ct = default);
}
