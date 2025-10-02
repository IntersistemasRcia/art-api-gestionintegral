using APIArt.core.Models.FormulariosRAR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace APIArt.logic.Context.Configs;

public class RefAgenteCausanteCfg : IEntityTypeConfiguration<RefAgenteCausante>
{
    public void Configure(EntityTypeBuilder<RefAgenteCausante> entity)
    {
        entity.HasKey(e => e.Interno);

        entity.ToTable("RefAgenteCausante");

        entity.Property(e => e.Interno).ValueGeneratedNever();
        entity.Property(e => e.AgenteCausante)
            .HasMaxLength(500)
            .IsUnicode(false);
        entity.Property(e => e.AgenteTipo)
            .HasMaxLength(50)
            .IsUnicode(false);
    }
}
