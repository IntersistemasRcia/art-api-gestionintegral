using APIArt.core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class RefEstablecimientoCfg : IEntityTypeConfiguration<RefEstablecimiento>
{
    public void Configure(EntityTypeBuilder<RefEstablecimiento> builder)
    {
        builder.HasKey(e => e.Interno).HasName("PK_Establecimiento");

        //builder.ToTable("RefEstablecimiento", tb =>
        //    {
        //        tb.HasTrigger("RefEstablecimiento_Insert");
        //        tb.HasTrigger("RefEstablecimiento_Update");
        //    });

        builder.HasIndex(e => new { e.CUIT, e.NroSucursal }, "PorCUITEstablecimiento");

        builder.Property(e => e.Ciiu).HasColumnName("CIIU");
        builder.Property(e => e.Ciiu2).HasColumnName("CIIU2");
        builder.Property(e => e.CodLocalidadSrt)
            .HasMaxLength(10)
            .IsUnicode(false)
            .HasColumnName("CodLocalidadSRT");
        builder.Property(e => e.Cp).HasColumnName("CP");
        builder.Property(e => e.Cpa)
            .HasMaxLength(8)
            .IsUnicode(false)
            .HasColumnName("CPA");
        builder.Property(e => e.CUIT).HasColumnName("CUIT");
        builder.Property(e => e.Descripcion)
            .HasMaxLength(127)
            .IsUnicode(false);
        builder.Property(e => e.DomicilioCalle)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.DomicilioDpto)
            .HasMaxLength(10)
            .IsUnicode(false);
        builder.Property(e => e.DomicilioEntreCalle1)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.DomicilioEntreCalle2)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.DomicilioNro)
            .HasMaxLength(10)
            .IsUnicode(false);
        builder.Property(e => e.DomicilioPiso)
            .HasMaxLength(10)
            .IsUnicode(false);
        builder.Property(e => e.Email)
            .HasMaxLength(100)
            .IsUnicode(false);
        builder.Property(e => e.EstadoAccion)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.EstadoSituacion)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.Nombre)
            .HasMaxLength(100)
            .IsUnicode(false);
        builder.Property(e => e.SRTLocalidadInterno).HasColumnName("SRTLocalidadInterno");
        builder.Property(e => e.Telefono)
            .HasMaxLength(100)
            .IsUnicode(false);
        builder.Property(e => e.Vinculado)
            .HasMaxLength(127)
            .IsUnicode(false);

        builder
            .HasOne(builder => builder.ReferenteDatos)
            .WithMany()
            .HasPrincipalKey(builder => builder.CUIT)
            .HasForeignKey(builder => builder.CUIT)
            .IsRequired();

        builder
            .HasOne(builder => builder.SRTLocalidad)
            .WithMany()
            .HasPrincipalKey(builder => builder.Interno)
            .HasForeignKey(builder => builder.SRTLocalidadInterno);
    }
}
