using InterRapidisimo.Logistica.Dominio.Enums;
using InterRapidisimo.Logistica.Dominio.Exceptions;
using InterRapidisimo.Logistica.Dominio.ValueObjects;

namespace InterRapidisimo.Logistica.Dominio.Entities;

public sealed class Envio
{
    public Guid Id { get; private set; }
    public long NumeroRemesa { get; private set; }
    public DateTime FechaRegistroUtc { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string UsuarioRegistro { get; private set; } = string.Empty;

    // Remitente (Origen y titular obligatorio de la factura)
    public TipoDocumento RemitenteTipoDocumento { get; private set; }
    public string RemitenteNumeroDocumento { get; private set; } = string.Empty;
    public string RemitentePrimerNombre { get; private set; } = string.Empty;
    public string? RemitenteSegundoNombre { get; private set; }
    public string RemitentePrimerApellido { get; private set; } = string.Empty;
    public string? RemitenteSegundoApellido { get; private set; }
    public int RemitenteCiudadId { get; private set; }
    public string RemitenteCiudadNombre { get; private set; } = string.Empty;
    public string RemitenteDireccion { get; private set; } = string.Empty;
    public string RemitenteTelefono { get; private set; } = string.Empty;

    // Destinatario (Destino)
    public TipoDocumento DestinatarioTipoDocumento { get; private set; }
    public string DestinatarioNumeroDocumento { get; private set; } = string.Empty;
    public string DestinatarioPrimerNombre { get; private set; } = string.Empty;
    public string? DestinatarioSegundoNombre { get; private set; }
    public string DestinatarioPrimerApellido { get; private set; } = string.Empty;
    public string? DestinatarioSegundoApellido { get; private set; }
    public int DestinatarioCiudadId { get; private set; }
    public string DestinatarioCiudadNombre { get; private set; } = string.Empty;
    public string DestinatarioDireccion { get; private set; } = string.Empty;
    public string DestinatarioTelefono { get; private set; } = string.Empty;

    // Paquete
    public decimal LargoM { get; private set; }
    public decimal AnchoM { get; private set; }
    public decimal AltoM { get; private set; }
    public decimal VolumenM3 { get; private set; }
    public decimal PesoKg { get; private set; }
    public decimal ValorDeclarado { get; private set; }

    // Snapshot histórico de liquidación (inmutable tras la venta)
    public decimal ValorBruto { get; private set; }
    public decimal PorcentajeValorDeclarado { get; private set; }
    public decimal CargoValorDeclarado { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal PorcentajeIva { get; private set; }
    public decimal ValorIva { get; private set; }
    public decimal TotalPagar { get; private set; }

    public string RemitenteNombreCompleto => FormatearNombre(
        RemitentePrimerNombre, RemitenteSegundoNombre, RemitentePrimerApellido, RemitenteSegundoApellido);

    public string DestinatarioNombreCompleto => FormatearNombre(
        DestinatarioPrimerNombre, DestinatarioSegundoNombre, DestinatarioPrimerApellido, DestinatarioSegundoApellido);

    private Envio() { }

    public static Envio Crear(
        PersonaEnvio remitente,
        PersonaEnvio destinatario,
        DimensionesPaquete dimensiones,
        decimal pesoKg,
        decimal valorDeclarado,
        ResultadoLiquidacion liquidacion,
        Guid usuarioId,
        string usuarioRegistro)
    {
        ArgumentNullException.ThrowIfNull(remitente);
        ArgumentNullException.ThrowIfNull(destinatario);
        ArgumentNullException.ThrowIfNull(dimensiones);
        ArgumentNullException.ThrowIfNull(liquidacion);

        if (usuarioId == Guid.Empty)
        {
            throw new ReglaNegocioException("USUARIO_ID_REQUERIDO", "El identificador del usuario es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(usuarioRegistro))
        {
            throw new ReglaNegocioException("USUARIO_REGISTRO_REQUERIDO", "El usuario que registra la venta es obligatorio.");
        }

        return new Envio
        {
            Id = Guid.CreateVersion7(),
            FechaRegistroUtc = DateTime.UtcNow,
            UsuarioId = usuarioId,
            UsuarioRegistro = usuarioRegistro.Trim(),

            RemitenteTipoDocumento = remitente.Documento.Tipo,
            RemitenteNumeroDocumento = remitente.Documento.Numero,
            RemitentePrimerNombre = remitente.PrimerNombre,
            RemitenteSegundoNombre = remitente.SegundoNombre,
            RemitentePrimerApellido = remitente.PrimerApellido,
            RemitenteSegundoApellido = remitente.SegundoApellido,
            RemitenteCiudadId = remitente.CiudadId,
            RemitenteCiudadNombre = remitente.CiudadNombre,
            RemitenteDireccion = remitente.Direccion,
            RemitenteTelefono = remitente.Telefono,

            DestinatarioTipoDocumento = destinatario.Documento.Tipo,
            DestinatarioNumeroDocumento = destinatario.Documento.Numero,
            DestinatarioPrimerNombre = destinatario.PrimerNombre,
            DestinatarioSegundoNombre = destinatario.SegundoNombre,
            DestinatarioPrimerApellido = destinatario.PrimerApellido,
            DestinatarioSegundoApellido = destinatario.SegundoApellido,
            DestinatarioCiudadId = destinatario.CiudadId,
            DestinatarioCiudadNombre = destinatario.CiudadNombre,
            DestinatarioDireccion = destinatario.Direccion,
            DestinatarioTelefono = destinatario.Telefono,

            LargoM = dimensiones.LargoM,
            AnchoM = dimensiones.AnchoM,
            AltoM = dimensiones.AltoM,
            VolumenM3 = liquidacion.VolumenM3,
            PesoKg = pesoKg,
            ValorDeclarado = valorDeclarado,

            ValorBruto = liquidacion.ValorBruto,
            PorcentajeValorDeclarado = liquidacion.PorcentajeValorDeclarado,
            CargoValorDeclarado = liquidacion.CargoValorDeclarado,
            Subtotal = liquidacion.Subtotal,
            PorcentajeIva = liquidacion.PorcentajeIva,
            ValorIva = liquidacion.ValorIva,
            TotalPagar = liquidacion.TotalPagar
        };
    }

    private static string FormatearNombre(string p1, string? p2, string a1, string? a2)
        => string.Join(" ", new[] { p1, p2, a1, a2 }.Where(s => !string.IsNullOrWhiteSpace(s)));
}
