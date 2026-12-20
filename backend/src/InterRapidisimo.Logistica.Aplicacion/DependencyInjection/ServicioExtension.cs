using System.Reflection;
using FluentValidation;
using InterRapidisimo.Logistica.Aplicacion.Ports.In;
using InterRapidisimo.Logistica.Aplicacion.UseCases;
using InterRapidisimo.Logistica.Dominio.Services;
using Microsoft.Extensions.DependencyInjection;

namespace InterRapidisimo.Logistica.Aplicacion.DependencyInjection;

public static class ServicioExtension
{
    public static IServiceCollection AddAplicacion(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddSingleton<ILiquidacionEnvioService, LiquidacionEnvioService>();

        services.AddScoped<IAutenticarUsuarioUseCase, AutenticarUsuarioUseCase>();
        services.AddScoped<IObtenerCiudadesUseCase, ObtenerCiudadesUseCase>();
        services.AddScoped<IObtenerConfiguracionTarifariaUseCase, ObtenerConfiguracionTarifariaUseCase>();
        services.AddScoped<IActualizarParametroNegocioUseCase, ActualizarParametroNegocioUseCase>();
        services.AddScoped<IRegistrarEnvioUseCase, RegistrarEnvioUseCase>();
        services.AddScoped<IObtenerEnvioPorRemesaUseCase, ObtenerEnvioPorRemesaUseCase>();
        services.AddScoped<IObtenerReporteVentasUseCase, ObtenerReporteVentasUseCase>();

        return services;
    }
}
