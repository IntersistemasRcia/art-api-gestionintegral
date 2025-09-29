using APIArt.core.Models.FormulariosRAR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class FormularioRARDetalleCfg : IEntityTypeConfiguration<FormularioRARDetalle>
{
    public void Configure(EntityTypeBuilder<FormularioRARDetalle> entity)
    {
        entity.HasKey(e => e.Interno);

        entity.ToTable("FormulariosRARDetalle");

        entity.Property(e => e.CUIL).HasColumnName("CUIL");
        entity.Property(e => e.FechaFinExposicion).HasColumnType("datetime");
        entity.Property(e => e.FechaIngreso).HasColumnType("datetime");
        entity.Property(e => e.FechaInicioExposicion).HasColumnType("datetime");
        entity.Property(e => e.FechaUltimoExamenMedico).HasColumnType("datetime");
        entity.Property(e => e.InternoFormulariosRAR).HasColumnName("InternoFormulariosRAR");
        entity.Property(e => e.Nombre)
            .HasMaxLength(50)
            .IsUnicode(false);
        entity.Property(e => e.SectorTarea)
            .HasMaxLength(50)
            .IsUnicode(false);

        entity
            .HasOne(d => d.RefAgenteCausante)
            .WithMany()
            .HasForeignKey(d => d.CodigoAgente)
            .HasPrincipalKey(d => d.Codigo)
            .IsRequired();
    }
}
