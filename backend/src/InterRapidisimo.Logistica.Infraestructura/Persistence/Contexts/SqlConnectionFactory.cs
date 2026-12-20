using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace InterRapidisimo.Logistica.Infraestructura.Persistence.Contexts;

public interface ISqlConnectionFactory
{
    IDbConnection CrearConexion();
}

public sealed class SqlConnectionFactory(IConfiguration configuration) : ISqlConnectionFactory
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no está configurada.");

    public IDbConnection CrearConexion() => new SqlConnection(_connectionString);
}
