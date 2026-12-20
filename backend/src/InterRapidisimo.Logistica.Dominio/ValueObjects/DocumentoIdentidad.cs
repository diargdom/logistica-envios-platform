using System.Text.RegularExpressions;
using InterRapidisimo.Logistica.Dominio.Enums;
using InterRapidisimo.Logistica.Dominio.Exceptions;

namespace InterRapidisimo.Logistica.Dominio.ValueObjects;

public sealed partial record DocumentoIdentidad
{
    public TipoDocumento Tipo { get; }
    public string Numero { get; }

    public DocumentoIdentidad(TipoDocumento tipo, string numero)
    {
        if (!Enum.IsDefined(tipo))
        {
            throw new ReglaNegocioException("TIPO_DOCUMENTO_INVALIDO", "El tipo de documento no es válido.");
        }

        string limpio = numero?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(limpio))
        {
            throw new ReglaNegocioException("NUMERO_DOCUMENTO_REQUERIDO", "El número de documento es obligatorio.");
        }

        bool esValido = tipo switch
        {
            TipoDocumento.CC => SoloDigitosCcRegex().IsMatch(limpio),
            TipoDocumento.CE => SoloDigitosCeRegex().IsMatch(limpio),
            TipoDocumento.NIT => SoloDigitosNitRegex().IsMatch(limpio),
            TipoDocumento.Pasaporte => AlfanumericoPasaporteRegex().IsMatch(limpio),
            _ => false
        };

        if (!esValido)
        {
            throw new ReglaNegocioException(
                "NUMERO_DOCUMENTO_INVALIDO",
                $"El número de documento '{limpio}' no cumple el formato permitido para {tipo}.");
        }

        Tipo = tipo;
        Numero = tipo == TipoDocumento.Pasaporte ? limpio.ToUpperInvariant() : limpio;
    }

    [GeneratedRegex(@"^\d{5,12}$")]
    private static partial Regex SoloDigitosCcRegex();

    [GeneratedRegex(@"^\d{5,12}$")]
    private static partial Regex SoloDigitosCeRegex();

    [GeneratedRegex(@"^\d{8,12}$")]
    private static partial Regex SoloDigitosNitRegex();

    [GeneratedRegex(@"^[A-Za-z0-9]{5,15}$")]
    private static partial Regex AlfanumericoPasaporteRegex();
}
