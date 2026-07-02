using core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace core.Context.Configs;

/// <summary>
/// Configuración de SRTLocalidad.
/// NOTA: Esta entidad es ignorada en APIArtDbContext.OnModelCreating() porque se gestiona
/// directamente contra la BD sin ser parte del modelo de EF Core. Por eso no se aplica
/// esta configuración y no se generan migraciones para cambios en esta entidad.
/// </summary>
public class SRTLocalidadCfg : IEntityTypeConfiguration<SRTLocalidad>
{
    public void Configure(EntityTypeBuilder<SRTLocalidad> entity)
    {
        // Esta configuración no se aplica porque la entidad está ignorada en OnModelCreating
        entity.HasKey(e => e.Interno);

        entity.ToTable("SRTLocalidad", t => t.ExcludeFromMigrations());

        entity.Property(e => e.Nombre)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        entity.Property(e => e.Codigo)
            .HasColumnType("nvarchar(max)");

        entity.Property(e => e.NombreProvincia)
            .HasColumnType("nvarchar(max)");

        entity.Property(e => e.NombreCompleto)
            .HasColumnType("nvarchar(max)");

        entity.HasOne(d => d.SRTProvincia)
            .WithMany()
            .HasForeignKey(d => d.ProvinciaId);
    }
}
