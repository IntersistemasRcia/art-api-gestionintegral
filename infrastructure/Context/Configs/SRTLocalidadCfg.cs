using core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infrastructure.Context.Configs;

public class SRTLocalidadCfg : IEntityTypeConfiguration<SRTLocalidad>
{
    public void Configure(EntityTypeBuilder<SRTLocalidad> builder)
    {
        builder.HasKey(e => e.Interno);

        builder.ToTable("SRTLocalidad");

        builder.Property(e => e.Codigo)
            .HasMaxLength(4)
            .IsUnicode(false);
        builder.Property(e => e.Nombre)
            .HasMaxLength(47)
            .IsUnicode(false);
        builder.Property(e => e.NombreCompleto)
            .HasMaxLength(59)
            .IsUnicode(false);
        builder.Property(e => e.NombreProvincia)
            .HasMaxLength(9)
            .IsUnicode(false);
        builder.Property(e => e.ProvinciaDgi).HasColumnName("ProvinciaDGI");
    }
}
