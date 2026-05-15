using core.Models.SRT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace core.Context.Configs;

public class SRTComunicacionesLogCfg : IEntityTypeConfiguration<SRTComunicacionesLog>
{
    public void Configure(EntityTypeBuilder<SRTComunicacionesLog> builder)
    {
        builder.ToTable("SRTComunicacionesLog");

        builder.HasKey(e => e.Interno).HasName("SRT_Log_PorInterno");

        builder.Property(e => e.SvccPreInterno)
            .IsRequired();

        builder.Property(e => e.Cuit)
            .IsRequired();

        builder.Property(e => e.TipoProceso)
            .HasMaxLength(50)
            .IsUnicode(false);

        builder.Property(e => e.Usuario)
            .HasMaxLength(100)
            .IsUnicode(false);

        builder.Property(e => e.PayloadEnviado)
            .IsUnicode(false);

        builder.Property(e => e.PayloadRespuesta)
            .IsUnicode(false);

        builder.Property(e => e.ResultadoTecnico)
            .HasMaxLength(254)
            .IsUnicode(false);

        builder.Property(e => e.EstadoFuncional)
            .HasMaxLength(254)
            .IsUnicode(false);

        builder.Property(e => e.Observaciones)
            .HasMaxLength(254)
            .IsUnicode(false);

        // Indices
        builder.HasIndex(e => new { e.SvccPreInterno, e.Interno }, "SRT_Log_PorSVCC_Pre_Interno")
            .IsDescending(false, true);

        builder.HasIndex(e => new { e.IdPresentacion, e.Interno }, "SRT_Log_PorIdPresentacion")
            .IsDescending(false, true);

        builder.HasIndex(e => new { e.Cuit, e.Interno }, "SRT_Log_PorCUIT")
            .IsDescending(false, true);
    }
}
