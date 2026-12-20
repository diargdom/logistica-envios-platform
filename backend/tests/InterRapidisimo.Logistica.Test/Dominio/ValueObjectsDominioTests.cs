using InterRapidisimo.Logistica.Dominio.Enums;
using InterRapidisimo.Logistica.Dominio.Exceptions;
using InterRapidisimo.Logistica.Dominio.ValueObjects;

namespace InterRapidisimo.Logistica.Test.Dominio;

public sealed class ValueObjectsDominioTests
{
    [Fact]
    public void PersonaEnvio_ConTildesYNyDireccionValida_DebeConstruirseCorrectamente()
    {
        DocumentoIdentidad doc = new DocumentoIdentidad(TipoDocumento.CC, "1020304050");
        PersonaEnvio persona = new PersonaEnvio(
            doc,
            primerNombre: "José",
            segundoNombre: "Andrés",
            primerApellido: "Peña",
            segundoApellido: "Muñoz",
            ciudadId: 1,
            ciudadNombre: "Bogotá D.C.",
            direccion: "Calle 45 # 12-34 Apto 201",
            telefono: "3203167772");

        Assert.Equal("José Andrés Peña Muñoz", persona.NombreCompleto);
    }

    [Theory]
    [InlineData("Juan123")]
    [InlineData("María@")]
    public void PersonaEnvio_ConCaracteresInvalidosEnNombre_DebeLanzarReglaNegocioException(string nombreInvalido)
    {
        DocumentoIdentidad doc = new DocumentoIdentidad(TipoDocumento.CC, "1020304050");

        Assert.Throws<ReglaNegocioException>(() => new PersonaEnvio(
            doc,
            primerNombre: nombreInvalido,
            segundoNombre: null,
            primerApellido: "Pérez",
            segundoApellido: null,
            ciudadId: 1,
            ciudadNombre: "Bogotá D.C.",
            direccion: "Calle 10 # 5-20",
            telefono: "3001234567"));
    }

    [Fact]
    public void DocumentoIdentidad_PasaporteAlfanumerico_DebePermitirseYNormalizarMayusculas()
    {
        DocumentoIdentidad doc = new DocumentoIdentidad(TipoDocumento.Pasaporte, "ab123456");

        Assert.Equal("AB123456", doc.Numero);
    }

    [Fact]
    public void DocumentoIdentidad_CcConLetras_DebeLanzarReglaNegocioException()
    {
        Assert.Throws<ReglaNegocioException>(() => new DocumentoIdentidad(TipoDocumento.CC, "12345ABC"));
    }
}
