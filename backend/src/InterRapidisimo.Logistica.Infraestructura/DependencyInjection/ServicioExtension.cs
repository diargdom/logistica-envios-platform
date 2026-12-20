using InterRapidisimo.Logistica.Aplicacion.Ports.Out;
using InterRapidisimo.Logistica.Infraestructura.Persistence.Contexts;
using InterRapidisimo.Logistica.Infraestructura.Persistence.Seeders;
using InterRapidisimo.Logistica.Infraestructura.Repositories;
using InterRapidisimo.Logistica.Infraestructura.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InterRapidisimo.Logistica.Infraestructura.DependencyInjection;

public static class ServicioExtension
{
    public static IServiceCollection AddInfraestructura(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no está configurada.");

        services.AddDbContext<LogisticaDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();

        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<ICiudadRepository, CiudadRepository>();
        services.AddScoped<IConfiguracionTarifariaRepository, ConfiguracionTarifariaRepository>();
        services.AddScoped<IEnvioRepository, EnvioRepository>();
        services.AddScoped<IReporteVentasQuery, ReporteVentasDapperRepository>();

        services.AddScoped<IDataSeeder, LogisticaDataSeeder>();

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
