using InterRapidisimo.Logistica.Dominio.Exceptions;

namespace InterRapidisimo.Logistica.Dominio.Entities;

public static class ClavesParametroNegocio
{
    public const string TarifaBase = "TARIFA_BASE";
    public const string PesoBaseKg = "PESO_BASE_KG";
    public const string ValorKgAdicional = "VALOR_KG_ADICIONAL";
    public const string ValorDeclaradoMaximo = "VALOR_DECLARADO_MAXIMO";
    public const string LimiteVolumetricoM3 = "LIMITE_VOLUMETRICO_M3";
    public const string PorcentajeIva = "PORCENTAJE_IVA";
}

public sealed class ParametroNegocio
{
    public int Id { get; private set; }
    public string Clave { get; private set; } = string.Empty;
    public decimal Valor { get; private set; }
    public string Descripcion { get; private set; } = string.Empty;
    public DateTime FechaActualizacionUtc { get; private set; }

    private ParametroNegocio() { }

    public ParametroNegocio(string clave, decimal valor, string descripcion)
    {
        Clave = clave;
        Valor = valor;
        Descripcion = descripcion;
        FechaActualizacionUtc = DateTime.UtcNow;
    }

    public void ActualizarValor(decimal nuevoValor)
    {
        bool exigePositivoEstricto = Clave is ClavesParametroNegocio.PesoBaseKg
            or ClavesParametroNegocio.ValorDeclaradoMaximo
            or ClavesParametroNegocio.LimiteVolumetricoM3;

        if (exigePositivoEstricto && nuevoValor <= 0m)
        {
            throw new ReglaNegocioException(
                "VALOR_PARAMETRO_INVALIDO",
                $"El parámetro '{Clave}' requiere un valor estrictamente mayor a 0.");
        }

        if (nuevoValor < 0m)
        {
            throw new ReglaNegocioException(
                "VALOR_PARAMETRO_INVALIDO",
                $"El parámetro '{Clave}' no puede tener un valor negativo.");
        }

        Valor = nuevoValor;
        FechaActualizacionUtc = DateTime.UtcNow;
    }
}
