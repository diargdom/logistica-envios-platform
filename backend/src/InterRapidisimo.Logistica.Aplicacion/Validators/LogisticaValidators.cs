using System.Text.RegularExpressions;
using FluentValidation;
using InterRapidisimo.Logistica.Aplicacion.DTOs;
using InterRapidisimo.Logistica.Dominio.Enums;

namespace InterRapidisimo.Logistica.Aplicacion.Validators;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.NombreUsuario)
            .NotEmpty().WithMessage("El nombre de usuario es obligatorio.")
            .MaximumLength(80);

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
            .MaximumLength(120);
    }
}

public sealed class ActualizarParametroRequestValidator : AbstractValidator<ActualizarParametroRequestDto>
{
    public ActualizarParametroRequestValidator()
    {
        RuleFor(x => x.Valor)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("El valor del parámetro no puede ser negativo.");
    }
}

public sealed partial class PersonaEnvioRequestValidator : AbstractValidator<PersonaEnvioRequestDto>
{
    public PersonaEnvioRequestValidator()
    {
        RuleFor(x => x.TipoDocumento)
            .NotEmpty().WithMessage("El tipo de documento es obligatorio.")
            .Must(v => Enum.TryParse<TipoDocumento>(v, ignoreCase: true, out TipoDocumento _))
            .WithMessage("El tipo de documento debe ser CC, CE, NIT o Pasaporte.");

        RuleFor(x => x.NumeroDocumento)
            .NotEmpty().WithMessage("El número de documento es obligatorio.")
            .Must((dto, numero) => ValidarDocumentoPorTipo(dto.TipoDocumento, numero))
            .WithMessage(dto => $"El número de documento no cumple el formato válido para {dto.TipoDocumento}.");

        RuleFor(x => x.PrimerNombre)
            .NotEmpty().WithMessage("El primer nombre es obligatorio.")
            .MaximumLength(60)
            .Matches(SoloLetrasRegex()).WithMessage("El primer nombre solo permite letras (incluyendo tildes y ñ).");

        RuleFor(x => x.SegundoNombre)
            .MaximumLength(60)
            .Matches(SoloLetrasRegex()).When(x => !string.IsNullOrWhiteSpace(x.SegundoNombre))
            .WithMessage("El segundo nombre solo permite letras (incluyendo tildes y ñ).");

        RuleFor(x => x.PrimerApellido)
            .NotEmpty().WithMessage("El primer apellido es obligatorio.")
            .MaximumLength(60)
            .Matches(SoloLetrasRegex()).WithMessage("El primer apellido solo permite letras (incluyendo tildes y ñ).");

        RuleFor(x => x.SegundoApellido)
            .MaximumLength(60)
            .Matches(SoloLetrasRegex()).When(x => !string.IsNullOrWhiteSpace(x.SegundoApellido))
            .WithMessage("El segundo apellido solo permite letras (incluyendo tildes y ñ).");

        RuleFor(x => x.CiudadId)
            .GreaterThan(0).WithMessage("Debe seleccionar una ciudad válida.");

        RuleFor(x => x.Direccion)
            .NotEmpty().WithMessage("La dirección es obligatoria.")
            .MaximumLength(200)
            .Matches(DireccionRegex()).WithMessage("La dirección solo permite caracteres alfanuméricos, espacios, '#' y '-'.");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("El teléfono es obligatorio.")
            .Matches(TelefonoRegex()).WithMessage("El teléfono debe contener únicamente dígitos numéricos (7 a 15 dígitos) sin espacios.");
    }

    private static bool ValidarDocumentoPorTipo(string? tipoRaw, string? numero)
    {
        if (string.IsNullOrWhiteSpace(numero) || !Enum.TryParse<TipoDocumento>(tipoRaw, true, out TipoDocumento tipo))
        {
            return false;
        }

        string limpio = numero.Trim();
        return tipo switch
        {
            TipoDocumento.CC => CcCeRegex().IsMatch(limpio),
            TipoDocumento.CE => CcCeRegex().IsMatch(limpio),
            TipoDocumento.NIT => NitRegex().IsMatch(limpio),
            TipoDocumento.Pasaporte => PasaporteRegex().IsMatch(limpio),
            _ => false
        };
    }

    [GeneratedRegex(@"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü]+$")]
    private static partial Regex SoloLetrasRegex();

    [GeneratedRegex(@"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü0-9\s#\-]+$")]
    private static partial Regex DireccionRegex();

    [GeneratedRegex(@"^\d{7,15}$")]
    private static partial Regex TelefonoRegex();

    [GeneratedRegex(@"^\d{5,12}$")]
    private static partial Regex CcCeRegex();

    [GeneratedRegex(@"^\d{8,12}$")]
    private static partial Regex NitRegex();

    [GeneratedRegex(@"^[A-Za-z0-9]{5,15}$")]
    private static partial Regex PasaporteRegex();
}

public sealed class RegistrarEnvioRequestValidator : AbstractValidator<RegistrarEnvioRequestDto>
{
    public RegistrarEnvioRequestValidator()
    {
        RuleFor(x => x.Remitente)
            .NotNull().WithMessage("Los datos del remitente son obligatorios.")
            .SetValidator(new PersonaEnvioRequestValidator());

        RuleFor(x => x.Destinatario)
            .NotNull().WithMessage("Los datos del destinatario son obligatorios.")
            .SetValidator(new PersonaEnvioRequestValidator());

        RuleFor(x => x.LargoM)
            .GreaterThan(0m).WithMessage("El largo debe ser mayor a 0 metros.");

        RuleFor(x => x.AnchoM)
            .GreaterThan(0m).WithMessage("El ancho debe ser mayor a 0 metros.");

        RuleFor(x => x.AltoM)
            .GreaterThan(0m).WithMessage("El alto debe ser mayor a 0 metros.");

        RuleFor(x => x.PesoKg)
            .GreaterThan(0m).WithMessage("El peso debe ser mayor a 0 kg.");

        RuleFor(x => x.ValorDeclarado)
            .GreaterThan(0m).WithMessage("El valor declarado debe ser mayor a $0.")
            .Must(v => decimal.Truncate(v) == v)
            .WithMessage("El valor declarado debe ser un valor entero en COP sin decimales.");
    }
}
