using InterRapidisimo.Logistica.Dominio.Entities;
using InterRapidisimo.Logistica.Dominio.ValueObjects;

namespace InterRapidisimo.Logistica.Dominio.Services;

public interface ILiquidacionEnvioService
{
    ResultadoLiquidacion Liquidar(
        DimensionesPaquete dimensiones,
        decimal pesoKg,
        decimal valorDeclarado,
        ConfiguracionTarifaria configuracion);
}
