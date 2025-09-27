using APIArt.core.Models.FormulariosRGRL;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class RespuestaFormularioCfg : IEntityTypeConfiguration<RespuestaFormulario>
{
    public void Configure(EntityTypeBuilder<RespuestaFormulario> entity)
    {
        entity.HasKey(e => e.Interno);

        entity.ToTable("RespuestasFormulario");

        //entity.Property(e => e.InternoFormulario).HasColumnName("InternoFormulario");
        entity.Property(e => e.CompletadoFechaHora).HasColumnType("datetime");
        entity.Property(e => e.CreacionFechaHora).HasColumnType("datetime");
        entity.Property(e => e.FechaSrt)
            .HasColumnType("datetime")
            .HasColumnName("FechaSRT");
        entity.Property(e => e.NotificacionFecha).HasColumnType("datetime");

        entity
            .HasOne(builder => builder.RefEstablecimiento)
            .WithMany()
            .HasPrincipalKey(builder => builder.Interno)
            .HasForeignKey(builer => builer.InternoEstablecimiento)
            .IsRequired();

        entity
            .HasOne(builder => builder.Formulario)
            .WithMany()
            .HasPrincipalKey(builder => builder.Interno)
            .HasForeignKey(builer => builer.InternoFormulario)
            .IsRequired();

        entity
            .HasMany(builder => builder.RespuestasCuestionario)
            .WithOne()
            .HasPrincipalKey(builder => builder.Interno)
            .HasForeignKey(builer => builer.InternoRespuestaFormulario);

        entity
            .HasMany(builder => builder.RespuestasResponsable)
            .WithOne()
            .HasPrincipalKey(builder => builder.Interno)
            .HasForeignKey(builer => builer.InternoRespuestaFormulario);

        entity
            .HasMany(builder => builder.RespuestasContratista)
            .WithOne()
            .HasPrincipalKey(builder => builder.Interno)
            .HasForeignKey(builer => builer.InternoRespuestaFormulario);

        entity
            .HasMany(builder => builder.RespuestasGremio)
            .WithOne()
            .HasPrincipalKey(builder => builder.Interno)
            .HasForeignKey(builer => builer.InternoRespuestaFormulario);
    }
}
