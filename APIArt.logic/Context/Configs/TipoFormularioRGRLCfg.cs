using APIArt.core.Models.FormulariosRGRL;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class TipoFormularioRGRLCfg : IEntityTypeConfiguration<Formulario>
{
    public void Configure(EntityTypeBuilder<Formulario> builder)
    {
            builder.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);

        builder.HasMany(f => f.Secciones)
            .WithOne(s => s.Formulario)
            .HasForeignKey(s => s.InternoFormulario)
            .HasPrincipalKey(f => f.Interno);
    }
}
