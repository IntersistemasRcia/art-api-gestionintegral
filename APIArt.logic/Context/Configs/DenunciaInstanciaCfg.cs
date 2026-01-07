using APIArt.core.Models.Denuncias;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace ArtApiGestionIntegral.logic.Context.Configs;

public class DenunciaInstanciaCfg : IEntityTypeConfiguration<DenunciaInstancia>
{
    public void Configure(EntityTypeBuilder<DenunciaInstancia> builder)
    {
        builder.HasKey(e => e.Interno).HasName("PorInternoDenunciaInstancia");

        builder.Property(e => e.AutorizacionEstado)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.Comentario)
            .HasMaxLength(2000)
            .IsUnicode(false);
        builder.Property(e => e.FechaHora).HasColumnType("datetime");
        builder.Property(e => e.Formulario).HasColumnType("image");
        builder.Property(e => e.ProximoControlMedicoFechaHora).HasColumnType("datetime");
        builder.Property(e => e.TipoInstancia)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoFechaHora).HasColumnType("datetime");
        builder.Property(e => e.TrasladoIdaDesdeDirBarrio)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoIdaDesdeDirCalle)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoIdaDesdeDirEntreCalle1)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoIdaDesdeDirEntreCalle2)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoIdaDesdeDirNro)
            .HasMaxLength(10)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoIdaHastaDirBarrio)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoIdaHastaDirCalle)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoIdaHastaDirEntreCalle1)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoIdaHastaDirEntreCalle2)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoIdaHastaDirNro)
            .HasMaxLength(10)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoPrestadorCuit).HasColumnName("TrasladoPrestadorCUIT");
        builder.Property(e => e.TrasladoTipo)
            .HasMaxLength(30)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoVueltaDesdeDirBarrio)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoVueltaDesdeDirCalle)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoVueltaDesdeDirEntreCalle1)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoVueltaDesdeDirEntreCalle2)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoVueltaDesdeDirNro)
            .HasMaxLength(10)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoVueltaHastaDirBarrio)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoVueltaHastaDirCalle)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoVueltaHastaDirEntreCalle1)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoVueltaHastaDirEntreCalle2)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.TrasladoVueltaHastaDirNro)
            .HasMaxLength(10)
            .IsUnicode(false);

        builder.HasMany(e => e.DenunciaInstanciaImagenes)
            .WithOne()
            .HasPrincipalKey(di => di.Interno)
            .HasForeignKey(di => di.InternoDenInst)
            .OnDelete(DeleteBehavior.ClientSetNull);
    }
}
