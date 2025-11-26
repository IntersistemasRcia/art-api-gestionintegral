using APIArt.core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class ObraSocialCfg : IEntityTypeConfiguration<RefObraSocial>
{
    public void Configure(EntityTypeBuilder<RefObraSocial> builder)
    {
        builder.HasKey(e => e.Interno).HasName("PorInternoRefObraSocial");

        builder.ToTable("RefObraSocial");

        builder.HasIndex(e => e.Rnos, "PorCodigoObraSocial");

        builder.Property(e => e.CP)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("cp");
        builder.Property(e => e.Denominacion)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("denominacion");
        builder.Property(e => e.Domicilio)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("domicilio");
        builder.Property(e => e.EMail)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("e_mail");
        builder.Property(e => e.Localidad)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("localidad");
        builder.Property(e => e.Organismo)
            .HasMaxLength(6)
            .IsUnicode(false)
            .IsFixedLength()
            .HasColumnName("organismo");
        builder.Property(e => e.OtrosTelefonos)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("otros_telefonos");
        builder.Property(e => e.Provincia)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("provincia");
        builder.Property(e => e.Rnos).HasColumnName("rnos");
        builder.Property(e => e.Sigla)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("sigla");
        builder.Property(e => e.Telefono)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("telefono");
        builder.Property(e => e.Web)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("web");
    }
}
