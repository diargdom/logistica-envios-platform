using FluentValidation;
using InterRapidisimo.Logistica.Aplicacion.DTOs;
using InterRapidisimo.Logistica.Aplicacion.Ports.In;
using InterRapidisimo.Logistica.Aplicacion.Ports.Out;
using InterRapidisimo.Logistica.Dominio.Entities;

namespace InterRapidisimo.Logistica.Aplicacion.UseCases;

public sealed class ObtenerCiudadesUseCase(ICiudadRepository ciudadRepository) : IObtenerCiudadesUseCase
{
    public async Task<IReadOnlyList<CiudadDto>> EjecutarAsync(CancellationToken ct = default)
    {
        IReadOnlyList<Ciudad> ciudades = await ciudadRepository.ObtenerTodasAsync(ct);
        return ciudades
            .Select(c => new CiudadDto(c.Id, c.CodigoDane, c.Nombre, c.Departamento))
            .ToList();
    }
}

public sealed class ObtenerConfiguracionTarifariaUseCase(
    IConfiguracionTarifariaRepository configuracionRepository) : IObtenerConfiguracionTarifariaUseCase
{
    public async Task<ConfiguracionTarifariaDto> EjecutarAsync(CancellationToken ct = default)
    {
        ConfiguracionTarifaria config = await configuracionRepository.ObtenerActualAsync(ct);

        return new ConfiguracionTarifariaDto(
            TarifaBase: config.TarifaBase,
            PesoBaseKg: config.PesoBaseKg,
            ValorKgAdicional: config.ValorKgAdicional,
            ValorDeclaradoMaximo: config.ValorDeclaradoMaximo,
            LimiteVolumetricoM3: config.LimiteVolumetricoM3,
            PorcentajeIva: config.PorcentajeIva,
            RangosValorDeclarado: config.RangosValorDeclarado
                .Select(r => new RangoValorDeclaradoDto(
                    r.Codigo,
                    r.ValorMinimoExclusivo,
                    r.ValorMaximoInclusivo,
                    r.PorcentajeRecargo,
                    r.Descripcion))
                .ToList());
    }
}

public sealed class ActualizarParametroNegocioUseCase(
    IConfiguracionTarifariaRepository configuracionRepository,
    IValidator<ActualizarParametroRequestDto> validator) : IActualizarParametroNegocioUseCase
{
    public async Task<ParametroNegocioDto> EjecutarAsync(
        string clave,
        ActualizarParametroRequestDto request,
        CancellationToken ct = default)
    {
        await validator.ValidateAndThrowAsync(request, ct);

        string claveNormalizada = clave.Trim().ToUpperInvariant();
        ParametroNegocio parametro = await configuracionRepository.ObtenerParametroPorClaveAsync(claveNormalizada, ct)
            ?? throw new KeyNotFoundException($"No existe un parámetro de negocio con la clave '{claveNormalizada}'.");

        parametro.ActualizarValor(request.Valor);
        await configuracionRepository.ActualizarParametroAsync(parametro, ct);

        return new ParametroNegocioDto(
            Clave: parametro.Clave,
            Valor: parametro.Valor,
            Descripcion: parametro.Descripcion,
            FechaActualizacionUtc: DateTime.SpecifyKind(parametro.FechaActualizacionUtc, DateTimeKind.Utc));
    }
}
