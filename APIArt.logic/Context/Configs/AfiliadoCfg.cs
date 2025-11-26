using APIArt.core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class AfiliadoCfg : IEntityTypeConfiguration<AfiliadoDato>
{
    public void Configure(EntityTypeBuilder<AfiliadoDato> builder)
    {
        builder.HasKey(e => e.Interno).HasName("PorInternoAfiliadoDatos");

        builder.ToTable(tb => tb.HasTrigger("T_UsuariosWeb_AfiDat"));

        builder.HasIndex(e => e.CUIL, "Afi_PorCUIL").IsUnique();

        builder.Property(e => e.CodLocalidadSrt)
            .HasMaxLength(10)
            .IsFixedLength()
            .HasColumnName("CodLocalidadSRT");
        builder.Property(e => e.Comentario)
            .HasMaxLength(500)
            .IsFixedLength();
        builder.Property(e => e.DocTipo)
            .HasMaxLength(5)
            .IsFixedLength();
        builder.Property(e => e.DomicilioCalle).HasMaxLength(50);
        builder.Property(e => e.DomicilioDpto)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.DomicilioEntreCalle1)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.DomicilioEntreCalle2)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.DomicilioNro)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.DomicilioPiso)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.EMail)
            .HasMaxLength(50)
            .IsFixedLength()
            .HasColumnName("eMail");
        builder.Property(e => e.EstadoCivil)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.Nombre)
            .HasMaxLength(100)
            .IsFixedLength();
        builder.Property(e => e.Sexo)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.Telefono).HasMaxLength(50);

        builder.HasOne(x => x.Pais).WithMany().HasForeignKey(x => x.Nacionalidad);
    }
}
