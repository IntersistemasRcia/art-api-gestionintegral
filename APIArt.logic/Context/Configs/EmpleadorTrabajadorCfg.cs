using APIArt.core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class EmpleadorTrabajadorCfg : IEntityTypeConfiguration<EmpleadorTrabajador>
{
    public void Configure(EntityTypeBuilder<EmpleadorTrabajador> builder)
    {
        builder.HasKey(e => e.Interno).HasName("EmpTra_x_Interno");

        builder.HasIndex(e => e.CUIL, "EmpTra_x_CUIL");

        builder.HasIndex(e => e.CUIT, "EmpTra_x_CUIT");

        builder.HasIndex(e => new { e.CUIT, e.CUIL, e.Periodo, e.OrigenTipo }, "EmpTra_x_CUIT_CUIL_Periodo_Origen").IsUnique();

        builder.HasIndex(e => new { e.OrigenTipo, e.OrigenInterno }, "EmpTra_x_Origen").IsUnique();

        builder.HasIndex(e => e.Periodo, "EmpTra_x_Periodo");

        builder.Property(e => e.AltaFechaHora).HasColumnType("datetime");
        builder.Property(e => e.CUIL).HasColumnName("CUIL");
        builder.Property(e => e.CUIT).HasColumnName("CUIT");
        builder.Property(e => e.OrigenTipo)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
    }
}
