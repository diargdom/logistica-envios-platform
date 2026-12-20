using InterRapidisimo.Logistica.Dominio.Entities;
using InterRapidisimo.Logistica.Dominio.Exceptions;
using InterRapidisimo.Logistica.Dominio.Services;
using InterRapidisimo.Logistica.Dominio.ValueObjects;

namespace InterRapidisimo.Logistica.Test.Dominio;

public sealed class LiquidacionEnvioServiceTests
{
    private readonly LiquidacionEnvioService _sut = new();

    private static ConfiguracionTarifaria CrearConfiguracionEstandar(
        decimal tarifaBase = 45_000m,
        decimal pesoBaseKg = 5m,
        decimal valorKgAdicional = 2_000m,
        decimal valorDeclaradoMaximo = 1_500_000m,
        decimal limiteVolumetricoM3 = 1.2m,
        decimal porcentajeIva = 19m) =>
        new(
            tarifaBase,
            pesoBaseKg,
            valorKgAdicional,
            valorDeclaradoMaximo,
            limiteVolumetricoM3,
            porcentajeIva,
            [
                new RangoValorDeclarado("RANGO_VD_1", 0m, 100_000m, 1.0m, "Hasta $100.000"),
                new RangoValorDeclarado("RANGO_VD_2", 100_000m, 500_000m, 1.5m, "Mayor a $100.000 hasta $500.000"),
                new RangoValorDeclarado("RANGO_VD_3", 500_000m, 750_000m, 2.5m, "Mayor a $500.000 hasta $750.000"),
                new RangoValorDeclarado("RANGO_VD_4", 750_000m, 1_000_000m, 3.0m, "Mayor a $750.000 hasta $1.000.000"),
                new RangoValorDeclarado("RANGO_VD_5", 1_000_000m, 1_500_000m, 4.0m, "Mayor a $1.000.000 hasta $1.500.000")
            ]);

    [Fact]
    public void Liquidar_Ejemplo1Estandar_DebeRetornarValoresExactosDelEnunciado()
    {
        DimensionesPaquete dimensiones = new DimensionesPaquete(0.4m, 0.3m, 0.2m);
        ConfiguracionTarifaria config = CrearConfiguracionEstandar();

        ResultadoLiquidacion resultado = _sut.Liquidar(dimensiones, pesoKg: 4m, valorDeclarado: 80_000m, config);

        Assert.Equal(0.024m, resultado.VolumenM3);
        Assert.Equal(45_000.00m, resultado.ValorBruto);
        Assert.Equal(1.0m, resultado.PorcentajeValorDeclarado);
        Assert.Equal(450.00m, resultado.CargoValorDeclarado);
        Assert.Equal(45_450.00m, resultado.Subtotal);
        Assert.Equal(19m, resultado.PorcentajeIva);
        Assert.Equal(8_635.50m, resultado.ValorIva);
        Assert.Equal(54_085.50m, resultado.TotalPagar);
    }

    [Fact]
    public void Liquidar_Ejemplo2Intermedio_DebeRetornarValoresExactosDelEnunciado()
    {
        DimensionesPaquete dimensiones = new DimensionesPaquete(0.5m, 0.5m, 0.4m);
        ConfiguracionTarifaria config = CrearConfiguracionEstandar();

        ResultadoLiquidacion resultado = _sut.Liquidar(dimensiones, pesoKg: 8m, valorDeclarado: 600_000m, config);

        Assert.Equal(0.100m, resultado.VolumenM3);
        Assert.Equal(51_000.00m, resultado.ValorBruto);
        Assert.Equal(2.5m, resultado.PorcentajeValorDeclarado);
        Assert.Equal(1_275.00m, resultado.CargoValorDeclarado);
        Assert.Equal(52_275.00m, resultado.Subtotal);
        Assert.Equal(9_932.25m, resultado.ValorIva);
        Assert.Equal(62_207.25m, resultado.TotalPagar);
    }

    [Fact]
    public void Liquidar_Ejemplo3Pesado_DebeRetornarValoresExactosDelEnunciado()
    {
        DimensionesPaquete dimensiones = new DimensionesPaquete(1.0m, 1.0m, 1.0m);
        ConfiguracionTarifaria config = CrearConfiguracionEstandar();

        ResultadoLiquidacion resultado = _sut.Liquidar(dimensiones, pesoKg: 15m, valorDeclarado: 1_200_000m, config);

        Assert.Equal(1.000m, resultado.VolumenM3);
        Assert.Equal(65_000.00m, resultado.ValorBruto);
        Assert.Equal(4.0m, resultado.PorcentajeValorDeclarado);
        Assert.Equal(2_600.00m, resultado.CargoValorDeclarado);
        Assert.Equal(67_600.00m, resultado.Subtotal);
        Assert.Equal(12_844.00m, resultado.ValorIva);
        Assert.Equal(80_444.00m, resultado.TotalPagar);
    }

    [Theory]
    [InlineData(100_000, 1.0)]
    [InlineData(100_001, 1.5)]
    [InlineData(500_000, 1.5)]
    [InlineData(500_001, 2.5)]
    [InlineData(750_000, 2.5)]
    [InlineData(750_001, 3.0)]
    [InlineData(1_000_000, 3.0)]
    [InlineData(1_000_001, 4.0)]
    [InlineData(1_500_000, 4.0)]
    public void Liquidar_LimitesDeRangosValorDeclarado_DebeAplicarPorcentajeCorrecto(
        decimal valorDeclarado,
        decimal porcentajeEsperado)
    {
        DimensionesPaquete dimensiones = new DimensionesPaquete(1.2m, 1.0m, 1.0m);
        ConfiguracionTarifaria config = CrearConfiguracionEstandar();

        ResultadoLiquidacion resultado = _sut.Liquidar(dimensiones, pesoKg: 5m, valorDeclarado, config);

        Assert.Equal(1.2m, resultado.VolumenM3);
        Assert.Equal(porcentajeEsperado, resultado.PorcentajeValorDeclarado);
    }

    [Fact]
    public void Liquidar_PesoDecimalSuperiorA5Kg_DebeCalcularProporcionalExacto()
    {
        DimensionesPaquete dimensiones = new DimensionesPaquete(0.5m, 0.5m, 0.5m);
        ConfiguracionTarifaria config = CrearConfiguracionEstandar();

        ResultadoLiquidacion resultado = _sut.Liquidar(dimensiones, pesoKg: 5.5m, valorDeclarado: 100_000m, config);

        Assert.Equal(46_000.00m, resultado.ValorBruto);
        Assert.Equal(460.00m, resultado.CargoValorDeclarado);
        Assert.Equal(46_460.00m, resultado.Subtotal);
    }

    [Fact]
    public void Liquidar_ValorDeclaradoSuperiorAlTope_DebeLanzarValorDeclaradoExcedidoException()
    {
        DimensionesPaquete dimensiones = new DimensionesPaquete(0.5m, 0.5m, 0.5m);
        ConfiguracionTarifaria config = CrearConfiguracionEstandar();

        ValorDeclaradoExcedidoException ex = Assert.Throws<ValorDeclaradoExcedidoException>(
            () => _sut.Liquidar(dimensiones, pesoKg: 4m, valorDeclarado: 1_500_001m, config));

        Assert.Equal("VALOR_DECLARADO_EXCEDIDO", ex.Code);
    }

    [Theory]
    [InlineData(1.5, 1.0, 0.9)]
    [InlineData(1.21, 1.0, 1.0)]
    [InlineData(1.201, 1.0, 1.0)]
    public void Liquidar_VolumenSuperiorAlLimite_DebeLanzarVolumenExcedidoException(
        decimal largo,
        decimal ancho,
        decimal alto)
    {
        DimensionesPaquete dimensiones = new DimensionesPaquete(largo, ancho, alto);
        ConfiguracionTarifaria config = CrearConfiguracionEstandar();

        VolumenExcedidoException ex = Assert.Throws<VolumenExcedidoException>(
            () => _sut.Liquidar(dimensiones, pesoKg: 4m, valorDeclarado: 100_000m, config));

        Assert.Equal("VOLUMEN_EXCEDIDO", ex.Code);
    }

    [Fact]
    public void Liquidar_ParametrosModificadosDinamicamente_DebeReflejarNuevasTarifasSinConstantesQuemadas()
    {
        DimensionesPaquete dimensiones = new DimensionesPaquete(0.4m, 0.3m, 0.2m);
        ConfiguracionTarifaria configModificada = CrearConfiguracionEstandar(tarifaBase: 50_000m, porcentajeIva: 20m);

        ResultadoLiquidacion resultado = _sut.Liquidar(dimensiones, pesoKg: 4m, valorDeclarado: 80_000m, configModificada);

        Assert.Equal(50_000.00m, resultado.ValorBruto);
        Assert.Equal(500.00m, resultado.CargoValorDeclarado);
        Assert.Equal(50_500.00m, resultado.Subtotal);
        Assert.Equal(10_100.00m, resultado.ValorIva);
        Assert.Equal(60_600.00m, resultado.TotalPagar);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Liquidar_PesoCeroONegativo_DebeLanzarReglaNegocioException(decimal pesoInvalido)
    {
        DimensionesPaquete dimensiones = new DimensionesPaquete(0.4m, 0.3m, 0.2m);
        ConfiguracionTarifaria config = CrearConfiguracionEstandar();

        Assert.Throws<ReglaNegocioException>(
            () => _sut.Liquidar(dimensiones, pesoInvalido, valorDeclarado: 80_000m, config));
    }

    [Fact]
    public void ParametroNegocio_ActualizarValorValido_DebeActualizarValorYFecha()
    {
        ParametroNegocio parametro = new ParametroNegocio(ClavesParametroNegocio.TarifaBase, 45_000m, "Tarifa base");

        parametro.ActualizarValor(48_500m);

        Assert.Equal(48_500m, parametro.Valor);
    }

    [Fact]
    public void ParametroNegocio_LimiteVolumetricoEnCero_DebeLanzarReglaNegocioException()
    {
        ParametroNegocio parametro = new ParametroNegocio(ClavesParametroNegocio.LimiteVolumetricoM3, 1.2m, "Límite volumétrico");

        Assert.Throws<ReglaNegocioException>(() => parametro.ActualizarValor(0m));
    }
}
