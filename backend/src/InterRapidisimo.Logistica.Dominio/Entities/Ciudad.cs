namespace InterRapidisimo.Logistica.Dominio.Entities;

public sealed class Ciudad
{
    public int Id { get; private set; }
    public string CodigoDane { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public string Departamento { get; private set; } = string.Empty;

    private Ciudad() { }

    public Ciudad(string codigoDane, string nombre, string departamento)
    {
        CodigoDane = codigoDane;
        Nombre = nombre;
        Departamento = departamento;
    }
}
