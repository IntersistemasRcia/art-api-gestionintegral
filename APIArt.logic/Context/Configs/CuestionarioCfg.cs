using APIArt.core.Models.FormulariosRGRL;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

internal class CuestionarioCfg : IEntityTypeConfiguration<Cuestionario>
{
    public void Configure(EntityTypeBuilder<Cuestionario> builder)
    {
        builder.HasKey(e => e.Interno);

        builder.Property(e => e.BreakPdf).HasColumnName("BreakPDF");
        builder.Property(e => e.Comentario)
            .HasMaxLength(500)
            .IsUnicode(false);
        builder.Property(e => e.Pregunta)
            .HasMaxLength(400)
            .IsUnicode(false);       
    }
}
