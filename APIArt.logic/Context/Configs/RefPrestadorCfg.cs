using APIArt.core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class RefPrestadorCfg : IEntityTypeConfiguration<RefPrestador>
{
    public void Configure(EntityTypeBuilder<RefPrestador> builder)
    {
        builder.HasKey(e => e.Interno).HasName("PorInternoPrestador");

        builder.ToTable("RefPrestador");

        builder.HasIndex(e => e.CUIT, "PorCUITPrestador");

        builder.Property(e => e.CertificadoSss).HasColumnName("CertificadoSSS");
        builder.Property(e => e.CUIT).HasColumnName("CUIT");
        builder.Property(e => e.NombreFantasia)
            .HasMaxLength(127)
            .IsUnicode(false);
        builder.Property(e => e.Observaciones)
            .HasMaxLength(127)
            .IsUnicode(false);
        builder.Property(e => e.Referente)
            .HasMaxLength(100)
            .IsFixedLength();
    }
}
