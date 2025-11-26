using APIArt.core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class ProvinciaCfg : IEntityTypeConfiguration<SRTProvincia>
{
    public void Configure(EntityTypeBuilder<SRTProvincia> builder)
    {
        builder.HasKey(e => e.Interno).HasName("PK__SRTProvi__0A430DE8B22B81B4");

        builder.ToTable("SRTProvincias");

        builder.Property(e => e.Nombre)
            .HasMaxLength(9)
            .IsUnicode(false)
            .HasColumnName("NOMBRE");
        builder.Property(e => e.ProvinciaDGI).HasColumnName("PROVINCIADGI");
    }
}
