namespace InterRapidisimo.Logistica.Dominio.Entities;

public sealed class Usuario
{
    public Guid Id { get; private set; }
    public string NombreUsuario { get; private set; } = string.Empty;
    public string NombreCompleto { get; private set; } = string.Empty;
    public string Rol { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public bool Activo { get; private set; }
    public DateTime FechaCreacionUtc { get; private set; }

    private Usuario() { }

    public Usuario(string nombreUsuario, string nombreCompleto, string rol, string passwordHash)
    {
        Id = Guid.CreateVersion7();
        NombreUsuario = nombreUsuario.Trim().ToLowerInvariant();
        NombreCompleto = nombreCompleto.Trim();
        Rol = rol.Trim();
        PasswordHash = passwordHash;
        Activo = true;
        FechaCreacionUtc = DateTime.UtcNow;
    }
}
