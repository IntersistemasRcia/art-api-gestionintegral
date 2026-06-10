using core.Models.SRT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtApiGestionIntegral.logic.Context.Configs;

public class SRTComercializadorOrganizadorCfg : IEntityTypeConfiguration<SRTComercializadorOrganizador>
{
    public void Configure(EntityTypeBuilder<SRTComercializadorOrganizador> builder)
    {
        builder.ToTable("SRTComercializadoresOrganizadores", t => t.ExcludeFromMigrations());
        //builder.HasOne(x => x.ReferenteDatos)
        //    .WithMany()
        //    .HasForeignKey(x => x.ReferenteDatosInterno)
        //    .IsRequired(false);
    }
}
