using System.Text.RegularExpressions;
using InterRapidisimo.Logistica.Dominio.Exceptions;

namespace InterRapidisimo.Logistica.Dominio.ValueObjects;

public sealed partial record PersonaEnvio
{
    public DocumentoIdentidad Documento { get; }
    public string PrimerNombre { get; }
    public string? SegundoNombre { get; }
    public string PrimerApellido { get; }
    public string? SegundoApellido { get; }
    public int CiudadId { get; }
    public string CiudadNombre { get; }
    public string Direccion { get; }
    public string Telefono { get; }

    public string NombreCompleto => string.Join(
        " ",
        new[] { PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido }
            .Where(s => !string.IsNullOrWhiteSpace(s)));

    public PersonaEnvio(
        DocumentoIdentidad documento,
        string primerNombre,
        string? segundoNombre,
        string primerApellido,
        string? segundoApellido,
        int ciudadId,
        string ciudadNombre,
        string direccion,
        string telefono)
    {
        Documento = documento ?? throw new ReglaNegocioException("DOCUMENTO_REQUERIDO", "El documento es obligatorio.");
        PrimerNombre = ValidarNombreObligatorio(primerNombre, "Primer nombre");
        SegundoNombre = ValidarNombreOpcional(segundoNombre, "Segundo nombre");
        PrimerApellido = ValidarNombreObligatorio(primerApellido, "Primer apellido");
        SegundoApellido = ValidarNombreOpcional(segundoApellido, "Segundo apellido");

        if (ciudadId <= 0 || string.IsNullOrWhiteSpace(ciudadNombre))
        {
            throw new ReglaNegocioException("CIUDAD_INVALIDA", "La ciudad es obligatoria.");
        }

        string dirLimpia = direccion?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(dirLimpia) || !DireccionRegex().IsMatch(dirLimpia))
        {
            throw new ReglaNegocioException(
                "DIRECCION_INVALIDA",
                "La dirección es obligatoria y solo permite caracteres alfanuméricos, espacios, '#' y '-'.");
        }

        string telLimpio = telefono?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(telLimpio) || !TelefonoRegex().IsMatch(telLimpio))
        {
            throw new ReglaNegocioException(
                "TELEFONO_INVALIDO",
                "El teléfono es obligatorio y debe contener únicamente dígitos numéricos sin espacios.");
        }

        CiudadId = ciudadId;
        CiudadNombre = ciudadNombre.Trim();
        Direccion = dirLimpia;
        Telefono = telLimpio;
    }

    private static string ValidarNombreObligatorio(string? valor, string campo)
    {
        string limpio = valor?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(limpio) || !SoloLetrasRegex().IsMatch(limpio))
        {
            throw new ReglaNegocioException(
                "NOMBRE_INVALIDO",
                $"{campo} es obligatorio y solo permite letras (incluyendo tildes y ñ).");
        }

        return limpio;
    }

    private static string? ValidarNombreOpcional(string? valor, string campo)
    {
        string? limpio = valor?.Trim();
        if (string.IsNullOrWhiteSpace(limpio))
        {
            return null;
        }

        if (!SoloLetrasRegex().IsMatch(limpio))
        {
            throw new ReglaNegocioException(
                "NOMBRE_INVALIDO",
                $"{campo} solo permite letras (incluyendo tildes y ñ).");
        }

        return limpio;
    }

    [GeneratedRegex(@"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü]+$")]
    private static partial Regex SoloLetrasRegex();

    [GeneratedRegex(@"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü0-9\s#\-]+$")]
    private static partial Regex DireccionRegex();

    [GeneratedRegex(@"^\d{7,15}$")]
    private static partial Regex TelefonoRegex();
}
