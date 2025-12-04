using APIArt.core.Models.Denuncias;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class DenunciaSiniestroCfg : IEntityTypeConfiguration<DenunciaSiniestro>
{
    public void Configure(EntityTypeBuilder<DenunciaSiniestro> builder)
    {
        builder.HasKey(e => e.Interno).HasName("PorInternoDenunciaSiniestro");

        builder.ToTable("DenunciaSiniestro");

        builder.Property(e => e.AccidenteCalle)
            .HasMaxLength(30)
            .IsFixedLength();
        builder.Property(e => e.AccidenteCodLocalidad)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.AccidenteDpto)
            .HasMaxLength(20)
            .IsFixedLength();
        builder.Property(e => e.AccidenteEntreCalle1)
            .HasMaxLength(30)
            .IsFixedLength();
        builder.Property(e => e.AccidenteEntreCalle2)
            .HasMaxLength(30)
            .IsFixedLength();
        builder.Property(e => e.AccidenteNro)
            .HasMaxLength(20)
            .IsFixedLength();
        builder.Property(e => e.AccidentePiso)
            .HasMaxLength(20)
            .IsFixedLength();
        builder.Property(e => e.AfiCbu).HasColumnName("AfiCBU");
        builder.Property(e => e.AfiJornadaHabitual)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.AfiManoHabil)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.AfiSituacionContractual)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.AfiTurnoHabitual)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.CeseIltfecha).HasColumnName("CeseILTFecha");
        builder.Property(e => e.CeseIltmotivo)
            .HasMaxLength(10)
            .IsFixedLength()
            .HasColumnName("CeseILTMotivo");
        builder.Property(e => e.Comentario)
            .HasMaxLength(501)
            .IsFixedLength();
        builder.Property(e => e.Cronico)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.DefuncionFecha).HasColumnType("datetime");
        builder.Property(e => e.Descripcion)
            .HasMaxLength(1000)
            .IsFixedLength();
        builder.Property(e => e.Diagnostico1)
            .HasMaxLength(4)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.Diagnostico2)
            .HasMaxLength(4)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.Diagnostico3)
            .HasMaxLength(4)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.EnViaPublica)
            .HasMaxLength(40)
            .IsFixedLength();
        builder.Property(e => e.EpagenteCausante).HasColumnName("EPAgenteCausante");
        builder.Property(e => e.EpcodigoExamenDeteccion)
            .HasMaxLength(100)
            .IsFixedLength()
            .HasColumnName("EPCodigoExamenDeteccion");
        builder.Property(e => e.EpexamenPeriodico)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength()
            .HasColumnName("EPExamenPeriodico");
        builder.Property(e => e.EpfechaDiagnostico).HasColumnName("EPFechaDiagnostico");
        builder.Property(e => e.EpfechaDiagnostico1).HasColumnName("EPFechaDiagnostico1");
        builder.Property(e => e.EpfechaDiagnostico2).HasColumnName("EPFechaDiagnostico2");
        builder.Property(e => e.EpfechaDiagnostico3).HasColumnName("EPFechaDiagnostico3");
        builder.Property(e => e.EpfechaUltimoExamen).HasColumnName("EPFechaUltimoExamen");
        builder.Property(e => e.EpmesesExposicion).HasColumnName("EPMesesExposicion");
        builder.Property(e => e.Eptipo)
            .HasMaxLength(30)
            .IsFixedLength()
            .HasColumnName("EPTipo");
        builder.Property(e => e.Especialidad1)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.Especialidad2)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.Especialidad3)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.Estado)
            .HasMaxLength(20)
            .IsFixedLength();
        builder.Property(e => e.EstresPostraumatico)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.ExpedienteNumero)
            .HasMaxLength(20)
            .IsFixedLength();
        builder.Property(e => e.FormaIngreso)
            .HasMaxLength(2)
            .IsUnicode(false);
        builder.Property(e => e.GranInvalidez)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.HorarioJornada)
            .HasMaxLength(100)
            .IsFixedLength();
        builder.Property(e => e.HorarioRotativo)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.IncapacidadLaboralPermanenteTipo)
            .HasMaxLength(4)
            .IsFixedLength();
        builder.Property(e => e.IndicadorPosibleFraude)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.Intercurrencia)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.NotificacionRechazoMotivo)
            .HasMaxLength(20)
            .IsFixedLength();
        builder.Property(e => e.Ocasion)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.PatologiaTrazadora)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.PresentacionDenuncianteCuil).HasColumnName("PresentacionDenuncianteCUIL");
        builder.Property(e => e.PresentacionDenuncianteFirma).HasColumnType("image");
        builder.Property(e => e.PresentacionDenuncianteNombre)
            .HasMaxLength(100)
            .IsFixedLength();
        builder.Property(e => e.PresentacionFormulario).HasColumnType("image");
        builder.Property(e => e.Recalificacion)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.Roam)
            .HasMaxLength(4)
            .IsUnicode(false)
            .IsFixedLength()
            .HasColumnName("ROAM");
        builder.Property(e => e.RoamAnio).HasColumnName("ROAMAnio");
        builder.Property(e => e.RoamInterno).HasColumnName("ROAMInterno");
        builder.Property(e => e.RoamNumero).HasColumnName("ROAMNumero");
        builder.Property(e => e.SecuelasIncapacitantes)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.SiniestroCodigo)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.TareaHabitual)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.TipoAccidente)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.TomaConocimientoOrigen)
            .HasMaxLength(30)
            .IsFixedLength();
        builder.Property(e => e.TransitoriedadCeseMotivo)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.TratamientoPendiente)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
    }
}
