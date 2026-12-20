namespace InterRapidisimo.Logistica.Dominio.Exceptions;

public sealed class VolumenExcedidoException : DomainException
{
    public decimal VolumenCalculado { get; }
    public decimal LimiteVolumetrico { get; }

    public VolumenExcedidoException(decimal volumenCalculado, decimal limiteVolumetrico)
        : base(
            "VOLUMEN_EXCEDIDO",
            $"El volumen calculado ({volumenCalculado:0.###} m³) excede el límite volumétrico permitido ({limiteVolumetrico:0.###} m³).")
    {
        VolumenCalculado = volumenCalculado;
        LimiteVolumetrico = limiteVolumetrico;
    }
}
