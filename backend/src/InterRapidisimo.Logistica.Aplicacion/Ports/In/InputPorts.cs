using InterRapidisimo.Logistica.Aplicacion.DTOs;

namespace InterRapidisimo.Logistica.Aplicacion.Ports.In;

public interface IAutenticarUsuarioUseCase
{
    Task<LoginResponseDto> EjecutarAsync(LoginRequestDto request, CancellationToken ct = default);
}

public interface IObtenerCiudadesUseCase
{
    Task<IReadOnlyList<CiudadDto>> EjecutarAsync(CancellationToken ct = default);
}

public interface IObtenerConfiguracionTarifariaUseCase
{
    Task<ConfiguracionTarifariaDto> EjecutarAsync(CancellationToken ct = default);
}

public interface IActualizarParametroNegocioUseCase
{
    Task<ParametroNegocioDto> EjecutarAsync(
        string clave,
        ActualizarParametroRequestDto request,
        CancellationToken ct = default);
}

public interface IRegistrarEnvioUseCase
{
    Task<EnvioDetalleDto> EjecutarAsync(
        RegistrarEnvioRequestDto request,
        Guid usuarioId,
        string nombreUsuario,
        CancellationToken ct = default);
}

public interface IObtenerEnvioPorRemesaUseCase
{
    Task<EnvioDetalleDto> EjecutarAsync(long numeroRemesa, CancellationToken ct = default);
}

public interface IObtenerReporteVentasUseCase
{
    Task<IReadOnlyList<ReporteVentaItemDto>> EjecutarAsync(CancellationToken ct = default);
}
