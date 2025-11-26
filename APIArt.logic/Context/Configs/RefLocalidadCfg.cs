using APIArt.core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class RefLocalidadCfg : IEntityTypeConfiguration<RefLocalidad>
{
    public void Configure(EntityTypeBuilder<RefLocalidad> entity)
    {
        entity.HasKey(e => e.Interno);

        entity.ToTable("RefLocalidad");

        entity.Property(e => e.LitProvincia)
            .HasMaxLength(50)
            .IsUnicode(false);
        entity.Property(e => e.Nombre)
                    .HasMaxLength(200)
                    .IsUnicode(false);
        entity.Property(e => e.NombreCompleto)
                    .HasMaxLength(200)
                    .IsUnicode(false);
        entity.Property(e => e.Tipo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

        entity.HasOne(d => d.SRTProvincia)
            .WithMany()
            .HasForeignKey(d => d.Provincia)
            .HasConstraintName("FK_RefLocalidad_SRTProvincia");
    }
}
