using core.Models.SRT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace infrastructure.Context.Configs;

internal class SRTComercializadorAsociadosCfg : IEntityTypeConfiguration<SRTComercializadorAsociado>
{
    public void Configure(EntityTypeBuilder<SRTComercializadorAsociado> builder)
    {
        builder.ToTable("SRTComercializadorAsociados", t => t.ExcludeFromMigrations());
        builder.Property(e => e.Interno).HasColumnName("SRTComercializadorAsociadoInterno");
        builder.Property(e => e.SRTComercializadorInterno).HasColumnName("SRTComercializadorInterno");

        //builder.HasOne(e => e.SRTComercializador)
        //    .WithMany(e => e.ComercializadorAsociados)
        //    .HasForeignKey(e => e.SRTComercializadorInterno)
        //    .HasPrincipalKey(e => e.Interno);
    }
}
