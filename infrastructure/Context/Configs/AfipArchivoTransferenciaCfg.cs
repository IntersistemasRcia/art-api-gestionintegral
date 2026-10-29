using core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infrastructure.Context.Configs;

public class AfipArchivoTransferenciaCfg : IEntityTypeConfiguration<AfipArchivoTransferencia>
{
    public void Configure(EntityTypeBuilder<AfipArchivoTransferencia> builder)
    {
        builder.ToTable("AFIPArchivoTransferencias");

        builder.HasKey(e => e.Interno).HasName("AFIPArcTra_PorInterno");

        builder.HasIndex(e => e.AfipArchivoInterno, "AFIPArcTra_PorAfipArchivoInterno");

        builder.Property(e => e.Interno).HasColumnName("Interno");
        builder.Property(e => e.Registro).IsUnicode(false);
    }
}
