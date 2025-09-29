using APIArt.core.Models.FormulariosRAR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class FormularioRARCfg : IEntityTypeConfiguration<FormularioRAR>
{
    public void Configure(EntityTypeBuilder<FormularioRAR> entity)
    {
        entity.HasKey(e => e.Interno);

        entity.ToTable("FormulariosRAR");

        entity.Property(e => e.FechaCreacion)
            .HasDefaultValueSql("(getdate())")
            .HasColumnType("datetime");
        entity.Property(e => e.FechaPresentacion).HasColumnType("datetime");

        entity
            .HasMany(x => x.FormularioRARDetalle)
            .WithOne()
            .HasPrincipalKey(x => x.Interno)
            .HasForeignKey(x => x.InternoFormulariosRAR);

        entity
            .HasOne(builder => builder.RefEstablecimiento)
            .WithMany()
            .HasPrincipalKey(builder => builder.Interno)
            .HasForeignKey(builer => builer.InternoEstablecimiento)
            .IsRequired();
    }
}
