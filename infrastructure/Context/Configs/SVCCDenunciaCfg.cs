using core.Models.SVCC;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace core.Context.Configs;

public class SVCCDenunciaCfg : IEntityTypeConfiguration<SVCCDenuncia>
{
    public void Configure(EntityTypeBuilder<SVCCDenuncia> builder)
    {
        builder.ToTable("SVCCDenuncia");

        builder.HasKey(e => e.Interno).HasName("SVCCDen_PorInterno");

        builder.Property(e => e.Cuit)
            .HasPrecision(11, 0);

        // Indices
        builder.HasIndex(e => e.Cuit, "SVCCDen_PorCuit");

        builder.HasIndex(e => e.CodigoEstablecimientoEmpresa, "SVCCDen_PorCodigoEstablecimientoEmpresa");

        builder.HasIndex(e => e.CodigoDenuncia, "SVCCDen_PorCodigoDenuncia");

        builder.HasIndex(e => e.CodigoVisita, "SVCCDen_PorCodigoVisita");

        builder.HasIndex(e => e.Estado, "SVCCDen_PorEstado");

        builder.HasIndex(e => e.MotivoBaja, "SVCCDen_PorMotivoBaja");
    }
}
