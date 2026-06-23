using core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace core.Context.Configs;

public class SRTLocalidadCfg : IEntityTypeConfiguration<SRTLocalidad>
{
    public void Configure(EntityTypeBuilder<SRTLocalidad> entity)
    {
        entity.HasKey(e => e.Interno);

        entity.ToTable("SRTLocalidad");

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
            .HasForeignKey(d => d.SRTProvinciaInterno)
            .HasConstraintName("FK_SRTLocalidad_SRTProvincia_SRTProvinciaInterno");
    }
}
