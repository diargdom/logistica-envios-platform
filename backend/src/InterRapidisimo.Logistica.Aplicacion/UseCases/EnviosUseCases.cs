using FluentValidation;
using InterRapidisimo.Logistica.Aplicacion.DTOs;
using InterRapidisimo.Logistica.Aplicacion.Ports.In;
using InterRapidisimo.Logistica.Aplicacion.Ports.Out;
using InterRapidisimo.Logistica.Dominio.Entities;
using InterRapidisimo.Logistica.Dominio.Enums;
using InterRapidisimo.Logistica.Dominio.Exceptions;
using InterRapidisimo.Logistica.Dominio.Services;
using InterRapidisimo.Logistica.Dominio.ValueObjects;

namespace InterRapidisimo.Logistica.Aplicacion.UseCases;

public sealed class RegistrarEnvioUseCase(
    ICiudadRepository ciudadRepository,
    IConfiguracionTarifariaRepository configuracionRepository,
    IEnvioRepository envioRepository,
    ILiquidacionEnvioService liquidacionService,
    IValidator<RegistrarEnvioRequestDto> validator) : IRegistrarEnvioUseCase
{
    public async Task<EnvioDetalleDto> EjecutarAsync(
        RegistrarEnvioRequestDto request,
        Guid usuarioId,
        string nombreUsuario,
        CancellationToken ct = default)
    {
        await validator.ValidateAndThrowAsync(request, ct);

        Ciudad ciudadOrigen = await ciudadRepository.ObtenerPorIdAsync(request.Remitente.CiudadId, ct)
            ?? throw new ReglaNegocioException("CIUDAD_ORIGEN_NO_EXISTE", "La ciudad de origen seleccionada no existe.");

        Ciudad ciudadDestino = await ciudadRepository.ObtenerPorIdAsync(request.Destinatario.CiudadId, ct)
            ?? throw new ReglaNegocioException("CIUDAD_DESTINO_NO_EXISTE", "La ciudad de destino seleccionada no existe.");

        ConfiguracionTarifaria configuracion = await configuracionRepository.ObtenerActualAsync(ct);

        PersonaEnvio remitente = ConstruirPersona(request.Remitente, ciudadOrigen.Nombre);
        PersonaEnvio destinatario = ConstruirPersona(request.Destinatario, ciudadDestino.Nombre);
        DimensionesPaquete dimensiones = new DimensionesPaquete(request.LargoM, request.AnchoM, request.AltoM);

        ResultadoLiquidacion liquidacion = liquidacionService.Liquidar(
            dimensiones,
            request.PesoKg,
            request.ValorDeclarado,
            configuracion);

        Envio envio = Envio.Crear(
            remitente,
            destinatario,
            dimensiones,
            request.PesoKg,
            request.ValorDeclarado,
            liquidacion,
            usuarioId,
            nombreUsuario);

        Envio envioGuardado = await envioRepository.RegistrarAsync(envio, ct);
        return EnvioMapper.ADetalleDto(envioGuardado);
    }

    private static PersonaEnvio ConstruirPersona(PersonaEnvioRequestDto dto, string ciudadNombre)
    {
        TipoDocumento tipoDoc = Enum.Parse<TipoDocumento>(dto.TipoDocumento, ignoreCase: true);
        DocumentoIdentidad documento = new DocumentoIdentidad(tipoDoc, dto.NumeroDocumento);

        return new PersonaEnvio(
            documento,
            dto.PrimerNombre,
            dto.SegundoNombre,
            dto.PrimerApellido,
            dto.SegundoApellido,
            dto.CiudadId,
            ciudadNombre,
            dto.Direccion,
            dto.Telefono);
    }
}

public sealed class ObtenerEnvioPorRemesaUseCase(IEnvioRepository envioRepository) : IObtenerEnvioPorRemesaUseCase
{
    public async Task<EnvioDetalleDto> EjecutarAsync(long numeroRemesa, CancellationToken ct = default)
    {
        Envio envio = await envioRepository.ObtenerPorNumeroRemesaAsync(numeroRemesa, ct)
            ?? throw new KeyNotFoundException($"No se encontró ningún envío con el número de remesa {numeroRemesa}.");

        return EnvioMapper.ADetalleDto(envio);
    }
}

public sealed class ObtenerReporteVentasUseCase(IReporteVentasQuery reporteVentasQuery) : IObtenerReporteVentasUseCase
{
    public Task<IReadOnlyList<ReporteVentaItemDto>> EjecutarAsync(CancellationToken ct = default)
        => reporteVentasQuery.ListarVentasAsync(ct);
}

internal static class EnvioMapper
{
    public static EnvioDetalleDto ADetalleDto(Envio envio) => new(
        Id: envio.Id,
        NumeroRemesa: envio.NumeroRemesa,
        FechaRegistroUtc: DateTime.SpecifyKind(envio.FechaRegistroUtc, DateTimeKind.Utc),
        UsuarioRegistro: envio.UsuarioRegistro,
        Remitente: new PersonaEnvioResponseDto(
            TipoDocumento: envio.RemitenteTipoDocumento.ToString(),
            NumeroDocumento: envio.RemitenteNumeroDocumento,
            PrimerNombre: envio.RemitentePrimerNombre,
            SegundoNombre: envio.RemitenteSegundoNombre,
            PrimerApellido: envio.RemitentePrimerApellido,
            SegundoApellido: envio.RemitenteSegundoApellido,
            NombreCompleto: envio.RemitenteNombreCompleto,
            CiudadId: envio.RemitenteCiudadId,
            CiudadNombre: envio.RemitenteCiudadNombre,
            Direccion: envio.RemitenteDireccion,
            Telefono: envio.RemitenteTelefono),
        Destinatario: new PersonaEnvioResponseDto(
            TipoDocumento: envio.DestinatarioTipoDocumento.ToString(),
            NumeroDocumento: envio.DestinatarioNumeroDocumento,
            PrimerNombre: envio.DestinatarioPrimerNombre,
            SegundoNombre: envio.DestinatarioSegundoNombre,
            PrimerApellido: envio.DestinatarioPrimerApellido,
            SegundoApellido: envio.DestinatarioSegundoApellido,
            NombreCompleto: envio.DestinatarioNombreCompleto,
            CiudadId: envio.DestinatarioCiudadId,
            CiudadNombre: envio.DestinatarioCiudadNombre,
            Direccion: envio.DestinatarioDireccion,
            Telefono: envio.DestinatarioTelefono),
        LargoM: envio.LargoM,
        AnchoM: envio.AnchoM,
        AltoM: envio.AltoM,
        VolumenM3: envio.VolumenM3,
        PesoKg: envio.PesoKg,
        ValorDeclarado: envio.ValorDeclarado,
        ValorBruto: envio.ValorBruto,
        PorcentajeValorDeclarado: envio.PorcentajeValorDeclarado,
        CargoValorDeclarado: envio.CargoValorDeclarado,
        Subtotal: envio.Subtotal,
        PorcentajeIva: envio.PorcentajeIva,
        ValorIva: envio.ValorIva,
        TotalPagar: envio.TotalPagar);
}
