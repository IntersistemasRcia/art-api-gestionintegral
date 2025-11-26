using APIArt.core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class RoamCfg : IEntityTypeConfiguration<RefRoam>
{
    public void Configure(EntityTypeBuilder<RefRoam> builder)
    {
        builder.HasKey(e => e.Interno);

        builder.ToTable("RefROAM");

        builder.Property(e => e.ROAMDetalle)
            .HasMaxLength(500)
            .IsFixedLength()
            .HasColumnName("ROAMDetalle");        
    }
}
