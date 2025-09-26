using APIArt.core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;
using System.Reflection.Metadata;

namespace APIArt.logic.Context.Configs;

public class RefEmpleadorCfg : IEntityTypeConfiguration<RefEmpleador>
{
    public void Configure(EntityTypeBuilder<RefEmpleador> builder)
    {
        builder.Property(r => r.Interno)
            .UseIdentityColumn();

            builder.HasKey(e => e.Interno).HasName("PorInternoRefEmpleador");

            builder.ToTable("RefEmpleador", tb => tb.HasTrigger("T_UsuariosWeb_RefEmp"));

            builder.Property(e => e.Ciiu).HasColumnName("CIIU");
            builder.Property(e => e.Ciiusec1).HasColumnName("CIIUSec1");
            builder.Property(e => e.Ciiusec2).HasColumnName("CIIUSec2");
            builder.Property(e => e.Comentario)
                .HasMaxLength(1000)
                .IsFixedLength();
            builder.Property(e => e.Cuit).HasColumnName("CUIT");
            builder.Property(e => e.GrupoCiiu).HasColumnName("GrupoCIIU");
            builder.Property(e => e.Nombre1)
                .HasMaxLength(50)
                .IsFixedLength();
            builder.Property(e => e.Nombre2)
                .HasMaxLength(50)
                .IsFixedLength();
            builder.Property(e => e.NotificacionRgrl)
                .HasColumnType("datetime")
                .HasColumnName("NotificacionRGRL");
            builder.Property(e => e.VigenciaDesde).HasColumnName("Vigencia_Desde");
            builder.Property(e => e.VigenciaHasta).HasColumnName("Vigencia_Hasta");
    }
}
