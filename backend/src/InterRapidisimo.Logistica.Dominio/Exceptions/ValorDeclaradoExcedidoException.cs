namespace InterRapidisimo.Logistica.Dominio.Exceptions;

public sealed class ValorDeclaradoExcedidoException : DomainException
{
    public decimal ValorDeclarado { get; }
    public decimal TopeMaximo { get; }

    public ValorDeclaradoExcedidoException(decimal valorDeclarado, decimal topeMaximo)
        : base(
            "VALOR_DECLARADO_EXCEDIDO",
            $"El valor declarado (${valorDeclarado:N0}) supera el tope máximo permitido (${topeMaximo:N0}).")
    {
        ValorDeclarado = valorDeclarado;
        TopeMaximo = topeMaximo;
    }
}
