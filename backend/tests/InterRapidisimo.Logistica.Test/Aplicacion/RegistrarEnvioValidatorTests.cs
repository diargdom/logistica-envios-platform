using FluentValidation.Results;
using InterRapidisimo.Logistica.Aplicacion.DTOs;
using InterRapidisimo.Logistica.Aplicacion.Validators;

namespace InterRapidisimo.Logistica.Test.Aplicacion;

public sealed class RegistrarEnvioValidatorTests
{
    private readonly RegistrarEnvioRequestValidator _validator = new();

    private static RegistrarEnvioRequestDto CrearRequestValido() => new(
        Remitente: new PersonaEnvioRequestDto(
            TipoDocumento: "CC",
            NumeroDocumento: "1020304050",
            PrimerNombre: "Carlos",
            SegundoNombre: "Andrés",
            PrimerApellido: "Gómez",
            SegundoApellido: "Peña",
            CiudadId: 4,
            Direccion: "Calle 45 # 12-34",
            Telefono: "3203167772"),
        Destinatario: new PersonaEnvioRequestDto(
            TipoDocumento: "Pasaporte",
            NumeroDocumento: "AB123456",
            PrimerNombre: "María",
            SegundoNombre: null,
            PrimerApellido: "Ñáñez",
            SegundoApellido: null,
            CiudadId: 14,
            Direccion: "Carrera 70 # 10-20",
            Telefono: "3109876543"),
        LargoM: 0.4m,
        AnchoM: 0.3m,
        AltoM: 0.2m,
        PesoKg: 4m,
        ValorDeclarado: 80_000m);

    [Fact]
    public void Validate_RequestValido_DebePasarSinErrores()
    {
        ValidationResult result = _validator.Validate(CrearRequestValido());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_TelefonoConEspaciosOLetras_DebeFallar()
    {
        RegistrarEnvioRequestDto baseReq = CrearRequestValido();
        RegistrarEnvioRequestDto req = baseReq with { Remitente = baseReq.Remitente with { Telefono = "320 316 7772" } };

        ValidationResult result = _validator.Validate(req);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Telefono"));
    }

    [Fact]
    public void Validate_ValorDeclaradoConDecimales_DebeFallar()
    {
        RegistrarEnvioRequestDto req = CrearRequestValido() with { ValorDeclarado = 80_000.50m };

        ValidationResult result = _validator.Validate(req);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegistrarEnvioRequestDto.ValorDeclarado));
    }

    [Fact]
    public void Validate_DireccionConSimbolosNoPermitidos_DebeFallar()
    {
        RegistrarEnvioRequestDto baseReq = CrearRequestValido();
        RegistrarEnvioRequestDto req = baseReq with { Destinatario = baseReq.Destinatario with { Direccion = "Calle 10 @#$%" } };

        ValidationResult result = _validator.Validate(req);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Direccion"));
    }
}
