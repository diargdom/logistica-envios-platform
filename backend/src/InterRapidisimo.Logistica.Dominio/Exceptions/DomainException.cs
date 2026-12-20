namespace InterRapidisimo.Logistica.Dominio.Exceptions;

/// <summary>
/// Excepción base para violaciones de reglas de negocio en la capa de Dominio.
/// </summary>
public abstract class DomainException : Exception
{
    public string Code { get; }

    protected DomainException(string code, string message) : base(message)
    {
        Code = code;
    }
}
