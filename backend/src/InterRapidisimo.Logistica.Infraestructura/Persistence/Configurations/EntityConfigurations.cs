using InterRapidisimo.Logistica.Dominio.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InterRapidisimo.Logistica.Infraestructura.Persistence.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios", "dbo");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.NombreUsuario).HasMaxLength(80).IsRequired();
        builder.HasIndex(x => x.NombreUsuario).IsUnique();

        builder.Property(x => x.NombreCompleto).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Rol).HasMaxLength(40).IsRequired();
        builder.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Activo).IsRequired();
        builder.Property(x => x.FechaCreacionUtc).IsRequired();
    }
}

public sealed class CiudadConfiguration : IEntityTypeConfiguration<Ciudad>
{
    public void Configure(EntityTypeBuilder<Ciudad> builder)
    {
        builder.ToTable("Ciudades", "dbo");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.CodigoDane).HasMaxLength(10).IsRequired();
        builder.HasIndex(x => x.CodigoDane).IsUnique();

        builder.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
        builder.HasIndex(x => x.Nombre);

        builder.Property(x => x.Departamento).HasMaxLength(100).IsRequired();
    }
}

public sealed class ParametroNegocioConfiguration : IEntityTypeConfiguration<ParametroNegocio>
{
    public void Configure(EntityTypeBuilder<ParametroNegocio> builder)
    {
        builder.ToTable("ParametrosNegocio", "dbo");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Clave).HasMaxLength(60).IsRequired();
        builder.HasIndex(x => x.Clave).IsUnique();

        builder.Property(x => x.Valor).HasPrecision(18, 4).IsRequired();
        builder.Property(x => x.Descripcion).HasMaxLength(250).IsRequired();
        builder.Property(x => x.FechaActualizacionUtc).IsRequired();
    }
}

public sealed class RangoValorDeclaradoConfiguration : IEntityTypeConfiguration<RangoValorDeclarado>
{
    public void Configure(EntityTypeBuilder<RangoValorDeclarado> builder)
    {
        builder.ToTable("RangosValorDeclarado", "dbo");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Codigo).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.Codigo).IsUnique();

        builder.Property(x => x.ValorMinimoExclusivo).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.ValorMaximoInclusivo).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.PorcentajeRecargo).HasPrecision(5, 2).IsRequired();
        builder.Property(x => x.Descripcion).HasMaxLength(150).IsRequired();
    }
}

public sealed class EnvioConfiguration : IEntityTypeConfiguration<Envio>
{
    public void Configure(EntityTypeBuilder<Envio> builder)
    {
        builder.ToTable("Envios", "dbo");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.NumeroRemesa)
            .HasDefaultValueSql("NEXT VALUE FOR [dbo].[SeqNumeroRemesa]")
            .ValueGeneratedOnAdd()
            .IsRequired();
        builder.HasIndex(x => x.NumeroRemesa).IsUnique();

        builder.Property(x => x.FechaRegistroUtc).IsRequired();
        builder.HasIndex(x => x.FechaRegistroUtc).IsDescending();

        builder.Property(x => x.UsuarioId).IsRequired();
        builder.Property(x => x.UsuarioRegistro).HasMaxLength(80).IsRequired();

        // Remitente
        builder.Property(x => x.RemitenteTipoDocumento).HasConversion<byte>().IsRequired();
        builder.Property(x => x.RemitenteNumeroDocumento).HasMaxLength(20).IsRequired();
        builder.Property(x => x.RemitentePrimerNombre).HasMaxLength(60).IsRequired();
        builder.Property(x => x.RemitenteSegundoNombre).HasMaxLength(60);
        builder.Property(x => x.RemitentePrimerApellido).HasMaxLength(60).IsRequired();
        builder.Property(x => x.RemitenteSegundoApellido).HasMaxLength(60);
        builder.Property(x => x.RemitenteCiudadId).IsRequired();
        builder.Property(x => x.RemitenteCiudadNombre).HasMaxLength(100).IsRequired();
        builder.Property(x => x.RemitenteDireccion).HasMaxLength(200).IsRequired();
        builder.Property(x => x.RemitenteTelefono).HasMaxLength(20).IsRequired();

        // Destinatario
        builder.Property(x => x.DestinatarioTipoDocumento).HasConversion<byte>().IsRequired();
        builder.Property(x => x.DestinatarioNumeroDocumento).HasMaxLength(20).IsRequired();
        builder.Property(x => x.DestinatarioPrimerNombre).HasMaxLength(60).IsRequired();
        builder.Property(x => x.DestinatarioSegundoNombre).HasMaxLength(60);
        builder.Property(x => x.DestinatarioPrimerApellido).HasMaxLength(60).IsRequired();
        builder.Property(x => x.DestinatarioSegundoApellido).HasMaxLength(60);
        builder.Property(x => x.DestinatarioCiudadId).IsRequired();
        builder.Property(x => x.DestinatarioCiudadNombre).HasMaxLength(100).IsRequired();
        builder.Property(x => x.DestinatarioDireccion).HasMaxLength(200).IsRequired();
        builder.Property(x => x.DestinatarioTelefono).HasMaxLength(20).IsRequired();

        // Paquete
        builder.Property(x => x.LargoM).HasPrecision(10, 4).IsRequired();
        builder.Property(x => x.AnchoM).HasPrecision(10, 4).IsRequired();
        builder.Property(x => x.AltoM).HasPrecision(10, 4).IsRequired();
        builder.Property(x => x.VolumenM3).HasPrecision(10, 4).IsRequired();
        builder.Property(x => x.PesoKg).HasPrecision(10, 3).IsRequired();
        builder.Property(x => x.ValorDeclarado).HasPrecision(18, 2).IsRequired();

        // Snapshot liquidación
        builder.Property(x => x.ValorBruto).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.PorcentajeValorDeclarado).HasPrecision(5, 2).IsRequired();
        builder.Property(x => x.CargoValorDeclarado).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.Subtotal).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.PorcentajeIva).HasPrecision(5, 2).IsRequired();
        builder.Property(x => x.ValorIva).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.TotalPagar).HasPrecision(18, 2).IsRequired();

        // Relaciones FK
        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Ciudad>()
            .WithMany()
            .HasForeignKey(x => x.RemitenteCiudadId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Ciudad>()
            .WithMany()
            .HasForeignKey(x => x.DestinatarioCiudadId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Ignore(x => x.RemitenteNombreCompleto);
        builder.Ignore(x => x.DestinatarioNombreCompleto);
    }
}
