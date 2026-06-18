using core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infrastructure.Context.Configs;

public class VEmpleadorDDJJCfg : IEntityTypeConfiguration<VEmpleadorDdjj>
{
    public void Configure(EntityTypeBuilder<VEmpleadorDdjj> builder)
    {
        builder.Property(f => f.Interno).HasColumnName("Interno");
    }
}
