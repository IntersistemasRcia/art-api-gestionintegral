using core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infrastructure.Context.Configs;

public class VSiniestrosEmpleadorCfg : IEntityTypeConfiguration<VSiniestrosEmpleador>
{
    public void Configure(EntityTypeBuilder<VSiniestrosEmpleador> builder)
    {
        builder.Property(f => f.Interno).HasColumnName("Interno");
    }
}
