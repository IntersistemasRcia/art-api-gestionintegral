using core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infrastructure.Context.Configs;

public class AfipNominaCfg : IEntityTypeConfiguration<AfipNomina>
{
    public void Configure(EntityTypeBuilder<AfipNomina> builder)
    {
        builder.ToTable("AFIPNominas");

        builder.HasKey(e => e.Interno).HasName("AFIPNom_PorInterno");

        builder.HasIndex(e => e.AfipArchivoInterno, "AFIPNom_PorAfipArchivoInterno");

        builder.HasIndex(e => e.AFIPArchivoNominasInterno, "AFIPNom_PorAFIPArchivoNominasInterno");

        builder.HasIndex(e => new { e.CuitContribuyente, e.Periodo, e.CuitAportante }, "AFIPNom_PorCuitContribuyente");

        builder.HasIndex(e => new { e.Periodo, e.CuitContribuyente, e.CuitAportante }, "AFIPNom_PorPeriodo");

        builder.HasIndex(e => new { e.CuitAportante, e.Periodo, e.CuitContribuyente }, "AFIPNom_PorCuitAportante");

        builder.HasIndex(e => new { e.ObligacionNumero, e.ObligacionSecuencia }, "AFIPNom_PorObligacionNumero");

        builder.HasIndex(e => new { e.ObligacionSecuencia, e.ObligacionNumero }, "AFIPNom_PorObligacionSecuencia");

        builder.Property(e => e.Interno).HasColumnName("Interno");
        builder.Property(e => e.AFIPArchivoNominasInterno).HasColumnName("AFIPArchivoNominasInterno");
        builder.Property(e => e.CuitContribuyente).HasColumnType("decimal(11, 0)");
        builder.Property(e => e.ObligacionNumero).HasColumnType("decimal(12, 0)");
        builder.Property(e => e.CuitAportante).HasColumnType("decimal(11, 0)");
        builder.Property(e => e.FechaPresentacion).HasColumnType("date");
        builder.Property(e => e.FechaProceso).HasColumnType("date");
        builder.Property(e => e.ZonaGeografica).HasMaxLength(2).IsUnicode(false);
        builder.Property(e => e.PorcentajeReduccion).HasColumnType("decimal(4, 2)");
        builder.Property(e => e.PorcentajeAdicionalTareaRiesgosa).HasColumnType("decimal(4, 2)");
        builder.Property(e => e.RemuneracionTotal).HasColumnType("decimal(14, 2)");
        builder.Property(e => e.RemuneracionImponible).HasColumnType("decimal(14, 2)");
        builder.Property(e => e.AporteObligatorioSS).HasColumnType("decimal(11, 2)");
        builder.Property(e => e.AporteVoluntarioSS).HasColumnType("decimal(11, 2)");
        builder.Property(e => e.BaseImponibleAportes).HasColumnType("decimal(14, 2)");
        builder.Property(e => e.Sueldo).HasColumnType("decimal(14, 2)");
        builder.Property(e => e.SueldoAnualComplementario).HasColumnType("decimal(14, 2)");
        builder.Property(e => e.ImporteHorasExtras).HasColumnType("decimal(14, 2)");
        builder.Property(e => e.ImporteZonaDesfavorable).HasColumnType("decimal(14, 2)");
        builder.Property(e => e.ImporteVacaciones).HasColumnType("decimal(14, 2)");
        builder.Property(e => e.Adicionales).HasColumnType("decimal(14, 2)");
        builder.Property(e => e.Premios).HasColumnType("decimal(14, 2)");
        builder.Property(e => e.ConceptosNoRemunerativos).HasColumnType("decimal(14, 2)");
    }
}
