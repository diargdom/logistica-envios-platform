using FluentValidation;
using InterRapidisimo.Logistica.Aplicacion.DTOs;
using InterRapidisimo.Logistica.Aplicacion.Ports.In;
using InterRapidisimo.Logistica.Aplicacion.Ports.Out;
using InterRapidisimo.Logistica.Dominio.Entities;

namespace InterRapidisimo.Logistica.Aplicacion.UseCases;

public sealed class AutenticarUsuarioUseCase(
    IUsuarioRepository usuarioRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator,
    IValidator<LoginRequestDto> validator) : IAutenticarUsuarioUseCase
{
    public async Task<LoginResponseDto> EjecutarAsync(LoginRequestDto request, CancellationToken ct = default)
    {
        await validator.ValidateAndThrowAsync(request, ct);

        Usuario? usuario = await usuarioRepository.ObtenerPorNombreUsuarioAsync(request.NombreUsuario.Trim(), ct);
        if (usuario is null || !usuario.Activo || !passwordHasher.Verify(request.Password, usuario.PasswordHash))
        {
            throw new UnauthorizedAccessException("Credenciales inválidas. Verifique usuario y contraseña.");
        }

        (string token, DateTime expiraUtc) = jwtTokenGenerator.GenerarToken(usuario);

        return new LoginResponseDto(
            Token: token,
            ExpiraUtc: expiraUtc,
            NombreUsuario: usuario.NombreUsuario,
            NombreCompleto: usuario.NombreCompleto,
            Rol: usuario.Rol);
    }
}
