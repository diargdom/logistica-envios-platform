using InterRapidisimo.Logistica.Aplicacion.Ports.Out;
using InterRapidisimo.Logistica.Dominio.Entities;
using InterRapidisimo.Logistica.Infraestructura.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace InterRapidisimo.Logistica.Infraestructura.Persistence.Seeders;

/// <summary>
/// Data Seeder idempotente SOLO-INSERCIÓN.
/// Valida existencia únicamente por clave natural y NUNCA sobrescribe ni restaura
/// registros que hayan sido modificados directamente en base de datos.
/// </summary>
public sealed class LogisticaDataSeeder(
    LogisticaDbContext dbContext,
    IPasswordHasher passwordHasher) : IDataSeeder
{
    public async Task SeedAsync(CancellationToken ct = default)
    {
        await SeedUsuarioInicialAsync(ct);
        await SeedParametrosNegocioAsync(ct);
        await SeedRangosValorDeclaradoAsync(ct);
        await SeedCiudadesCapitalesAsync(ct);
    }

    private async Task SeedUsuarioInicialAsync(CancellationToken ct)
    {
        const string usuarioPrueba = "operador.logistico";
        bool existe = await dbContext.Usuarios
            .AsNoTracking()
            .AnyAsync(u => u.NombreUsuario == usuarioPrueba, ct);

        if (!existe)
        {
            string hash = passwordHasher.Hash("Inter2026*");
            dbContext.Usuarios.Add(new Usuario(
                nombreUsuario: usuarioPrueba,
                nombreCompleto: "Operador Logístico Inter Rapidísimo",
                rol: "OperadorLogistico",
                passwordHash: hash));

            await dbContext.SaveChangesAsync(ct);
        }
    }

    private async Task SeedParametrosNegocioAsync(CancellationToken ct)
    {
        HashSet<string> clavesExistentes = await dbContext.ParametrosNegocio
            .AsNoTracking()
            .Select(p => p.Clave)
            .ToHashSetAsync(StringComparer.OrdinalIgnoreCase, ct);

        ParametroNegocio[] defaults =
        [
            new(ClavesParametroNegocio.TarifaBase, 45_000m, "Tarifa base fija en COP para envíos hasta el peso base"),
            new(ClavesParametroNegocio.PesoBaseKg, 5m, "Peso base incluido en la tarifa inicial (kilogramos)"),
            new(ClavesParametroNegocio.ValorKgAdicional, 2_000m, "Valor en COP por cada kilogramo que exceda el peso base"),
            new(ClavesParametroNegocio.ValorDeclaradoMaximo, 1_500_000m, "Tope máximo permitido de valor declarado en COP"),
            new(ClavesParametroNegocio.LimiteVolumetricoM3, 1.2m, "Límite máximo volumétrico permitido en metros cúbicos (m³)"),
            new(ClavesParametroNegocio.PorcentajeIva, 19m, "Porcentaje de impuesto IVA aplicable sobre el subtotal liquidado")
        ];

        List<ParametroNegocio> faltantes = defaults.Where(p => !clavesExistentes.Contains(p.Clave)).ToList();
        if (faltantes.Count > 0)
        {
            dbContext.ParametrosNegocio.AddRange(faltantes);
            await dbContext.SaveChangesAsync(ct);
        }
    }

    private async Task SeedRangosValorDeclaradoAsync(CancellationToken ct)
    {
        HashSet<string> codigosExistentes = await dbContext.RangosValorDeclarado
            .AsNoTracking()
            .Select(r => r.Codigo)
            .ToHashSetAsync(StringComparer.OrdinalIgnoreCase, ct);

        RangoValorDeclarado[] defaults =
        [
            new("RANGO_VD_1", 0m, 100_000m, 1.0m, "Hasta $100.000"),
            new("RANGO_VD_2", 100_000m, 500_000m, 1.5m, "Mayor a $100.000 hasta $500.000"),
            new("RANGO_VD_3", 500_000m, 750_000m, 2.5m, "Mayor a $500.000 hasta $750.000"),
            new("RANGO_VD_4", 750_000m, 1_000_000m, 3.0m, "Mayor a $750.000 hasta $1.000.000"),
            new("RANGO_VD_5", 1_000_000m, 1_500_000m, 4.0m, "Mayor a $1.000.000 hasta $1.500.000")
        ];

        List<RangoValorDeclarado> faltantes = defaults.Where(r => !codigosExistentes.Contains(r.Codigo)).ToList();
        if (faltantes.Count > 0)
        {
            dbContext.RangosValorDeclarado.AddRange(faltantes);
            await dbContext.SaveChangesAsync(ct);
        }
    }

    private async Task SeedCiudadesCapitalesAsync(CancellationToken ct)
    {
        HashSet<string> codigosExistentes = await dbContext.Ciudades
            .AsNoTracking()
            .Select(c => c.CodigoDane)
            .ToHashSetAsync(StringComparer.OrdinalIgnoreCase, ct);

        Ciudad[] capitales =
        [
            new("81001", "Arauca", "Arauca"),
            new("63001", "Armenia", "Quindío"),
            new("08001", "Barranquilla", "Atlántico"),
            new("11001", "Bogotá D.C.", "Bogotá D.C. / Cundinamarca"),
            new("68001", "Bucaramanga", "Santander"),
            new("76001", "Cali", "Valle del Cauca"),
            new("13001", "Cartagena de Indias", "Bolívar"),
            new("54001", "Cúcuta", "Norte de Santander"),
            new("18001", "Florencia", "Caquetá"),
            new("73001", "Ibagué", "Tolima"),
            new("94001", "Inírida", "Guainía"),
            new("91001", "Leticia", "Amazonas"),
            new("17001", "Manizales", "Caldas"),
            new("05001", "Medellín", "Antioquia"),
            new("97001", "Mitú", "Vaupés"),
            new("86001", "Mocoa", "Putumayo"),
            new("23001", "Montería", "Córdoba"),
            new("41001", "Neiva", "Huila"),
            new("52001", "Pasto", "Nariño"),
            new("66001", "Pereira", "Risaralda"),
            new("19001", "Popayán", "Cauca"),
            new("99001", "Puerto Carreño", "Vichada"),
            new("27001", "Quibdó", "Chocó"),
            new("44001", "Riohacha", "La Guajira"),
            new("88001", "San Andrés", "Archipiélago de San Andrés, Providencia y Santa Catalina"),
            new("95001", "San José del Guaviare", "Guaviare"),
            new("47001", "Santa Marta", "Magdalena"),
            new("70001", "Sincelejo", "Sucre"),
            new("15001", "Tunja", "Boyacá"),
            new("20001", "Valledupar", "Cesar"),
            new("50001", "Villavicencio", "Meta"),
            new("85001", "Yopal", "Casanare")
        ];

        List<Ciudad> faltantes = capitales.Where(c => !codigosExistentes.Contains(c.CodigoDane)).ToList();
        if (faltantes.Count > 0)
        {
            dbContext.Ciudades.AddRange(faltantes);
            await dbContext.SaveChangesAsync(ct);
        }
    }
}
