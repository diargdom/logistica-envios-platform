namespace InterRapidisimo.Logistica.Aplicacion.DTOs;

public sealed record LoginRequestDto(
    string NombreUsuario,
    string Password);

public sealed record LoginResponseDto(
    string Token,
    DateTime ExpiraUtc,
    string NombreUsuario,
    string NombreCompleto,
    string Rol);

public sealed record CiudadDto(
    int Id,
    string CodigoDane,
    string Nombre,
    string Departamento);

public sealed record RangoValorDeclaradoDto(
    string Codigo,
    decimal ValorMinimoExclusivo,
    decimal ValorMaximoInclusivo,
    decimal PorcentajeRecargo,
    string Descripcion);

public sealed record ConfiguracionTarifariaDto(
    decimal TarifaBase,
    decimal PesoBaseKg,
    decimal ValorKgAdicional,
    decimal ValorDeclaradoMaximo,
    decimal LimiteVolumetricoM3,
    decimal PorcentajeIva,
    IReadOnlyList<RangoValorDeclaradoDto> RangosValorDeclarado);

public sealed record ActualizarParametroRequestDto(
    decimal Valor);

public sealed record ParametroNegocioDto(
    string Clave,
    decimal Valor,
    string Descripcion,
    DateTime FechaActualizacionUtc);

public sealed record PersonaEnvioRequestDto(
    string TipoDocumento,
    string NumeroDocumento,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    int CiudadId,
    string Direccion,
    string Telefono);

public sealed record RegistrarEnvioRequestDto(
    PersonaEnvioRequestDto Remitente,
    PersonaEnvioRequestDto Destinatario,
    decimal LargoM,
    decimal AnchoM,
    decimal AltoM,
    decimal PesoKg,
    decimal ValorDeclarado);

public sealed record PersonaEnvioResponseDto(
    string TipoDocumento,
    string NumeroDocumento,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    string NombreCompleto,
    int CiudadId,
    string CiudadNombre,
    string Direccion,
    string Telefono);

public sealed record EnvioDetalleDto(
    Guid Id,
    long NumeroRemesa,
    DateTime FechaRegistroUtc,
    string UsuarioRegistro,
    PersonaEnvioResponseDto Remitente,
    PersonaEnvioResponseDto Destinatario,
    decimal LargoM,
    decimal AnchoM,
    decimal AltoM,
    decimal VolumenM3,
    decimal PesoKg,
    decimal ValorDeclarado,
    decimal ValorBruto,
    decimal PorcentajeValorDeclarado,
    decimal CargoValorDeclarado,
    decimal Subtotal,
    decimal PorcentajeIva,
    decimal ValorIva,
    decimal TotalPagar);

public sealed record ReporteVentaItemDto(
    Guid Id,
    long NumeroRemesa,
    DateTime FechaRegistroUtc,
    string OrigenCiudad,
    string OrigenDireccion,
    string DestinoCiudad,
    string DestinoDireccion,
    decimal PesoKg,
    decimal ValorDeclarado,
    decimal TotalPagar);
