using InterRapidisimo.Logistica.Dominio.Exceptions;

namespace InterRapidisimo.Logistica.Dominio.ValueObjects;

public sealed record DimensionesPaquete
{
    public decimal LargoM { get; }
    public decimal AnchoM { get; }
    public decimal AltoM { get; }
    public decimal VolumenExactoM3 => LargoM * AnchoM * AltoM;
    public decimal VolumenM3 => Math.Round(VolumenExactoM3, 4, MidpointRounding.AwayFromZero);

    public DimensionesPaquete(decimal largoM, decimal anchoM, decimal altoM)
    {
        if (largoM <= 0 || anchoM <= 0 || altoM <= 0)
        {
            throw new ReglaNegocioException(
                "DIMENSIONES_INVALIDAS",
                "El largo, ancho y alto del paquete deben ser mayores a 0 metros.");
        }

        LargoM = largoM;
        AnchoM = anchoM;
        AltoM = altoM;
    }
}
