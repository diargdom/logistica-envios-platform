namespace InterRapidisimo.Logistica.Dominio.Entities;

public sealed class RangoValorDeclarado
{
    public int Id { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public decimal ValorMinimoExclusivo { get; private set; }
    public decimal ValorMaximoInclusivo { get; private set; }
    public decimal PorcentajeRecargo { get; private set; }
    public string Descripcion { get; private set; } = string.Empty;

    private RangoValorDeclarado() { }

    public RangoValorDeclarado(
        string codigo,
        decimal valorMinimoExclusivo,
        decimal valorMaximoInclusivo,
        decimal porcentajeRecargo,
        string descripcion)
    {
        Codigo = codigo;
        ValorMinimoExclusivo = valorMinimoExclusivo;
        ValorMaximoInclusivo = valorMaximoInclusivo;
        PorcentajeRecargo = porcentajeRecargo;
        Descripcion = descripcion;
    }

    public bool AplicaPara(decimal valorDeclarado)
        => valorDeclarado > ValorMinimoExclusivo && valorDeclarado <= ValorMaximoInclusivo;
}
