namespace InterRapidisimo.Logistica.Dominio.Exceptions;

public sealed class ReglaNegocioException : DomainException
{
    public ReglaNegocioException(string code, string message) : base(code, message)
    {
    }
}
