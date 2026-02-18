using ArtApiGestionIntegral.core.Models.SRT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtApiGestionIntegral.logic.Context.Configs;

public class SRTComercializadorGOrganizadorCfg : IEntityTypeConfiguration<SRTComercializadorGOrganizador>
{
    public void Configure(EntityTypeBuilder<SRTComercializadorGOrganizador> builder)
    {
        //builder.HasOne(x => x.ReferenteDatos)
        //    .WithMany()
        //    .HasForeignKey(x => x.ReferenteDatosInterno)
        //    .IsRequired(false);
    }
}
