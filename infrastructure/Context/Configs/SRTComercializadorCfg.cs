using core.Models.SRT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtApiGestionIntegral.logic.Context.Configs;

public class SRTComercializadorCfg : IEntityTypeConfiguration<SRTComercializador>
{
    public void Configure(EntityTypeBuilder<SRTComercializador> builder)
    {
        builder.HasKey(e => e.Interno).HasName("SRTCom_PorSRTComercializadorInterno");

        builder.ToTable("SRTComercializador", t => t.ExcludeFromMigrations());

        builder.HasIndex(e => e.Cuil, "SRTCom_PorCUIL");

        builder.HasIndex(e => e.ReferenteDatosInterno, "SRTCom_PorReferenteDatosInterno");

        builder.Property(e => e.Interno).HasColumnName("SRTComercializadorInterno");
        builder.Property(e => e.AplicaIva).HasColumnName("AplicaIVA");
        builder.Property(e => e.CanalInterviniente)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.Cuil).HasColumnName("CUIL");
        builder.Property(e => e.Email)
            .HasMaxLength(63)
            .IsUnicode(false);
        builder.Property(e => e.Matricula)
            .HasMaxLength(31)
            .IsUnicode(false);
        builder.Property(e => e.Movil)
            .HasMaxLength(31)
            .IsUnicode(false);
        builder.Property(e => e.Telefono)
            .HasMaxLength(31)
            .IsUnicode(false);

        builder.HasOne(x => x.ReferenteDatos)
            .WithMany()
            .HasForeignKey(x => x.ReferenteDatosInterno);

        builder.HasMany(x => x.ComercializadorAsociados)
            .WithOne()
            .HasForeignKey(x => x.SRTComercializadorInterno)
            .HasPrincipalKey(x => x.Interno);
    }
}
