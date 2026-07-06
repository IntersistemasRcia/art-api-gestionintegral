using core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infrastructure.Context.Configs;

public class AfiliadoCuentaCorrienteCfg : IEntityTypeConfiguration<AfiliadoCuentaCorriente>
{
    public void Configure(EntityTypeBuilder<AfiliadoCuentaCorriente> builder)
    {
        builder.Property(f => f.Interno).HasColumnName("Interno");

        //relaciones
        //builder
        //    .HasOne(a => a.AfiliadoDatos)
        //    .WithOne()
        //    .HasForeignKey<AfiliadoCuentaCorriente>(a => a.CuitAportante).HasPrincipalKey<AfiliadoDato>(b => b.CUIL)
        //    .IsRequired(false);
    }
}
