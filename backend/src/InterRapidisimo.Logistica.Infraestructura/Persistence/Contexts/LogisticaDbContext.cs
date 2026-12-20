using InterRapidisimo.Logistica.Dominio.Entities;
using Microsoft.EntityFrameworkCore;

namespace InterRapidisimo.Logistica.Infraestructura.Persistence.Contexts;

public sealed class LogisticaDbContext(DbContextOptions<LogisticaDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Ciudad> Ciudades => Set<Ciudad>();
    public DbSet<ParametroNegocio> ParametrosNegocio => Set<ParametroNegocio>();
    public DbSet<RangoValorDeclarado> RangosValorDeclarado => Set<RangoValorDeclarado>();
    public DbSet<Envio> Envios => Set<Envio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<long>("SeqNumeroRemesa", "dbo")
            .StartsAt(1_000_001)
            .IncrementsBy(1);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LogisticaDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
