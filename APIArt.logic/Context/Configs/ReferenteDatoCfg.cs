using APIArt.core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace APIArt.logic.Context.Configs;

public class ReferenteDatoCfg : IEntityTypeConfiguration<ReferenteDato>
{
    public void Configure(EntityTypeBuilder<ReferenteDato> builder)
    {
        builder.HasKey(e => e.Interno).HasName("PorInternoReferenteDatos");

        builder.HasIndex(e => e.RazonSocial, "PorRazonSocial");

        builder.HasIndex(e => e.CUIT, "RefDat_x_CUIT").IsUnique();

        builder.Property(e => e.ActividadPrincipal)
            .HasMaxLength(200)
            .IsUnicode(false);
        builder.Property(e => e.CodLocalidadSrt)
            .HasMaxLength(10)
            .IsFixedLength()
            .HasColumnName("CodLocalidadSRT");
        builder.Property(e => e.CUIT).HasColumnName("CUIT");
        builder.Property(e => e.DomicilioCalle)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.DomicilioDpto)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.DomicilioEntreCalle1)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.DomicilioEntreCalle2)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.DomicilioNro)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.DomicilioPiso)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.Email)
            .HasMaxLength(100)
            .IsUnicode(false)
            .HasColumnName("email");
        builder.Property(e => e.EstadoClave)
            .HasMaxLength(19)
            .IsUnicode(false);
        builder.Property(e => e.RazonSocial)
            .HasMaxLength(100)
            .IsUnicode(false);
        builder.Property(e => e.SrtlocalidadInterno).HasColumnName("SRTLocalidadInterno");
        builder.Property(e => e.Telefonos)
            .HasMaxLength(100)
            .IsUnicode(false);
        builder.Property(e => e.TipoClave)
            .HasMaxLength(19)
            .IsUnicode(false);
        builder.Property(e => e.TipoDocumento)
            .HasMaxLength(19)
            .IsUnicode(false);
        builder.Property(e => e.TipoPersona)
            .HasMaxLength(19)
            .IsUnicode(false);

        builder.HasOne(d => d.RefEmpleador)
            .WithMany()
            .HasPrincipalKey(d => d.CUIT)
            .HasForeignKey(d => d.CUIT)
            .IsRequired();
    }
}
