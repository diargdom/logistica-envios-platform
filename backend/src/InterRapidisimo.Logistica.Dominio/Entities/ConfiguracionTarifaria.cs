using InterRapidisimo.Logistica.Dominio.Exceptions;

namespace InterRapidisimo.Logistica.Dominio.Entities;

public sealed class ConfiguracionTarifaria
{
    public decimal TarifaBase { get; }
    public decimal PesoBaseKg { get; }
    public decimal ValorKgAdicional { get; }
    public decimal ValorDeclaradoMaximo { get; }
    public decimal LimiteVolumetricoM3 { get; }
    public decimal PorcentajeIva { get; }
    public IReadOnlyList<RangoValorDeclarado> RangosValorDeclarado { get; }

    public ConfiguracionTarifaria(
        decimal tarifaBase,
        decimal pesoBaseKg,
        decimal valorKgAdicional,
        decimal valorDeclaradoMaximo,
        decimal limiteVolumetricoM3,
        decimal porcentajeIva,
        IReadOnlyList<RangoValorDeclarado> rangosValorDeclarado)
    {
        if (tarifaBase < 0 || pesoBaseKg <= 0 || valorKgAdicional < 0 ||
            valorDeclaradoMaximo <= 0 || limiteVolumetricoM3 <= 0 || porcentajeIva < 0)
        {
            throw new ReglaNegocioException(
                "CONFIGURACION_TARIFARIA_INVALIDA",
                "Los parámetros tarifarios configurados en base de datos no son válidos.");
        }

        if (rangosValorDeclarado is null || rangosValorDeclarado.Count == 0)
        {
            throw new ReglaNegocioException(
                "RANGOS_VALOR_DECLARADO_VACIOS",
                "No existen rangos de valor declarado parametrizados en base de datos.");
        }

        TarifaBase = tarifaBase;
        PesoBaseKg = pesoBaseKg;
        ValorKgAdicional = valorKgAdicional;
        ValorDeclaradoMaximo = valorDeclaradoMaximo;
        LimiteVolumetricoM3 = limiteVolumetricoM3;
        PorcentajeIva = porcentajeIva;
        RangosValorDeclarado = rangosValorDeclarado
            .OrderBy(r => r.ValorMaximoInclusivo)
            .ToList();
    }
}
