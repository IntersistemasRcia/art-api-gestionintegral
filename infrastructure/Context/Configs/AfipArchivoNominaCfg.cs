using core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infrastructure.Context.Configs;

public class AfipArchivoNominaCfg : IEntityTypeConfiguration<AfipArchivoNomina>
{
    public void Configure(EntityTypeBuilder<AfipArchivoNomina> builder)
    {
        builder.ToTable("AFIPArchivoNominas");

        builder.HasKey(e => e.Interno).HasName("AFIPArcNom_PorInterno");

        builder.HasIndex(e => e.AfipArchivoInterno, "AFIPArcNom_PorAfipArchivoInterno");

        builder.Property(e => e.Interno).HasColumnName("Interno");
        builder.Property(e => e.Registro).IsUnicode(false);
    }
}
