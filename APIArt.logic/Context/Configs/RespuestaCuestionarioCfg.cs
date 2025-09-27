using APIArt.core.Models.FormulariosRGRL;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class RespuestaCuestionarioCfg : IEntityTypeConfiguration<RespuestaCuestionario>
{
    public void Configure(EntityTypeBuilder<RespuestaCuestionario> entity)
    {
        entity.HasKey(e => e.Interno);

        entity.ToTable("RespuestasCuestionario");

        entity.Property(e => e.EstadoAccion)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        entity.Property(e => e.EstadoSituacion)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        entity.Property(e => e.Observaciones)
            .HasMaxLength(100)
            .IsUnicode(false);
        entity.Property(e => e.Respuesta)
            .HasMaxLength(50)
            .IsUnicode(false);

        entity
            .HasOne(builder => builder.Cuestionario)
            .WithMany()
            .HasPrincipalKey(builder => builder.Interno)
            .HasForeignKey(builer => builer.InternoCuestionario)
            .IsRequired(false);
    }
}