using core.Models.SVCC;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace core.Context.Configs;

public class SVCCDenunciaDetalleCfg : IEntityTypeConfiguration<SVCCDenunciaDetalle>
{
    public void Configure(EntityTypeBuilder<SVCCDenunciaDetalle> builder)
    {
        builder.ToTable("SVCCDenunciaDetalle");

        builder.HasKey(e => e.Interno).HasName("SVCCDenDet_PorInterno");

        builder.Property(e => e.Observacion)
            .HasMaxLength(1000)
            .IsUnicode(false);

        // Indices
        builder.HasIndex(e => e.SvccDenunciaInterno, "SVCCDenDet_PorSVCCDenunciaInterno");

        builder.HasIndex(e => e.CodigoDetalle, "SVCCDenDet_PorCodigoDetalle");

        builder.HasIndex(e => e.CodigoResultado, "SVCCDenDet_PorCodigoResultado");

        builder.HasIndex(e => e.CodigoMotivo, "SVCCDenDet_PorCodigoMotivo");
    }
}
