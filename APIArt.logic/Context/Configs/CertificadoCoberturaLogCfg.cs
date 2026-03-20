using APIArt.core.Models.CertificadosCoberturaLog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class CertificadoCoberturaLogCfg : IEntityTypeConfiguration<CertificadoCoberturaLog>
{
    public void Configure(EntityTypeBuilder<CertificadoCoberturaLog> builder)
    {
        builder.ToTable("CertificadosCoberturaLog");

        builder.HasKey(e => e.Interno).HasName("PK_CertificadosCoberturaLog");

        builder.Property(e => e.CuitEmpleador)
            .IsRequired();

        builder.Property(e => e.Poliza)
            .IsRequired();

        builder.Property(e => e.RazonSocial)
            .HasMaxLength(255)
            .IsUnicode(false);

        builder.Property(e => e.Destinatario)
            .HasMaxLength(255)
            .IsUnicode(false);

        builder.Property(e => e.TipoCertificado)
            .HasMaxLength(50)
            .IsUnicode(false);

        builder.Property(e => e.FechaHora)
            .IsRequired();

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.CreatedBy)
            .HasMaxLength(100)
            .IsUnicode(false);

        builder.Property(e => e.DeletedBy)
            .HasMaxLength(100)
            .IsUnicode(false);

        builder.Property(e => e.DeletedObs)
            .HasMaxLength(500)
            .IsUnicode(false);

        builder.HasIndex(e => e.CuitEmpleador, "IX_CertificadosCoberturaLog_CuitEmpleador");
    }
}
