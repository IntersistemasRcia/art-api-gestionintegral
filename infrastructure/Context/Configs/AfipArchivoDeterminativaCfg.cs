using core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infrastructure.Context.Configs;

public class AfipArchivoDeterminativaCfg : IEntityTypeConfiguration<AfipArchivoDeterminativa>
{
    public void Configure(EntityTypeBuilder<AfipArchivoDeterminativa> builder)
    {
        builder.ToTable("AFIPArchivoDeterminativas");

        builder.HasKey(e => e.Interno).HasName("AFIPArcDet_PorInterno");

        builder.HasIndex(e => e.AfipArchivoInterno, "AFIPArcDet_PorAfipArchivoInterno");

        builder.Property(e => e.Interno).HasColumnName("Interno");
        builder.Property(e => e.Registro).IsUnicode(false);
    }
}
