namespace InterRapidisimo.Logistica.Dominio.ValueObjects;

public sealed record ResultadoLiquidacion(
    decimal VolumenM3,
    decimal ValorBruto,
    decimal PorcentajeValorDeclarado,
    decimal CargoValorDeclarado,
    decimal Subtotal,
    decimal PorcentajeIva,
    decimal ValorIva,
    decimal TotalPagar);
