using APIArt.core.Models.FormulariosRGRL;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class SeccionCfg : IEntityTypeConfiguration<Seccion>
{
    public void Configure(EntityTypeBuilder<Seccion> builder)
    {
        builder.HasKey(e => e.Interno);

        builder.Property(e => e.Interno).ValueGeneratedNever();
        builder.Property(e => e.InternoFormulario).HasColumnName("InternoFormulario");
        builder.Property(e => e.BreakPdf).HasColumnName("BreakPDF");
        builder.Property(e => e.Comentario)
            .HasMaxLength(500)
            .IsUnicode(false);
        builder.Property(e => e.Descripcion)
            .HasMaxLength(400)
            .IsUnicode(false);
        builder.Property(e => e.Planilla)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();

        builder.HasMany(d => d.Cuestionarios)
            .WithOne()
            .HasPrincipalKey(builder => builder.Interno)
            .HasForeignKey(builder => builder.InternoSeccion)
            .IsRequired();
    }
}
