using InterRapidisimo.Logistica.Dominio.Entities;
using InterRapidisimo.Logistica.Dominio.Exceptions;
using InterRapidisimo.Logistica.Dominio.ValueObjects;

namespace InterRapidisimo.Logistica.Dominio.Services;

public sealed class LiquidacionEnvioService : ILiquidacionEnvioService
{
    public ResultadoLiquidacion Liquidar(
        DimensionesPaquete dimensiones,
        decimal pesoKg,
        decimal valorDeclarado,
        ConfiguracionTarifaria configuracion)
    {
        ArgumentNullException.ThrowIfNull(dimensiones);
        ArgumentNullException.ThrowIfNull(configuracion);

        if (pesoKg <= 0m)
        {
            throw new ReglaNegocioException(
                "PESO_INVALIDO",
                "El peso del paquete debe ser mayor a 0 kg.");
        }

        if (valorDeclarado <= 0m)
        {
            throw new ReglaNegocioException(
                "VALOR_DECLARADO_INVALIDO",
                "El valor declarado debe ser mayor a $0.");
        }

        if (dimensiones.VolumenExactoM3 > configuracion.LimiteVolumetricoM3)
        {
            throw new VolumenExcedidoException(
                dimensiones.VolumenExactoM3,
                configuracion.LimiteVolumetricoM3);
        }

        if (valorDeclarado > configuracion.ValorDeclaradoMaximo)
        {
            throw new ValorDeclaradoExcedidoException(
                valorDeclarado,
                configuracion.ValorDeclaradoMaximo);
        }

        decimal pesoExcedente = pesoKg > configuracion.PesoBaseKg
            ? pesoKg - configuracion.PesoBaseKg
            : 0m;

        decimal valorBruto = Math.Round(
            configuracion.TarifaBase + (pesoExcedente * configuracion.ValorKgAdicional),
            2,
            MidpointRounding.AwayFromZero);

        RangoValorDeclarado rangoAplicable = configuracion.RangosValorDeclarado
            .FirstOrDefault(r => r.AplicaPara(valorDeclarado))
            ?? throw new ReglaNegocioException(
                "RANGO_VALOR_DECLARADO_NO_ENCONTRADO",
                $"No existe un rango tarifario configurado para un valor declarado de ${valorDeclarado:N0}.");

        decimal cargoValorDeclarado = Math.Round(
            valorBruto * (rangoAplicable.PorcentajeRecargo / 100m),
            2,
            MidpointRounding.AwayFromZero);

        decimal subtotal = valorBruto + cargoValorDeclarado;

        decimal valorIva = Math.Round(
            subtotal * (configuracion.PorcentajeIva / 100m),
            2,
            MidpointRounding.AwayFromZero);

        decimal totalPagar = subtotal + valorIva;

        return new ResultadoLiquidacion(
            VolumenM3: dimensiones.VolumenM3,
            ValorBruto: valorBruto,
            PorcentajeValorDeclarado: rangoAplicable.PorcentajeRecargo,
            CargoValorDeclarado: cargoValorDeclarado,
            Subtotal: subtotal,
            PorcentajeIva: configuracion.PorcentajeIva,
            ValorIva: valorIva,
            TotalPagar: totalPagar);
    }
}
