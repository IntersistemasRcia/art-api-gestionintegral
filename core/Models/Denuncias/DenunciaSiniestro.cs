using core.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace core.Models.Denuncias;

public partial class DenunciaSiniestro : AuditableModel
{
    public int Denuncia { get; set; }

    public string? Roam { get; set; }

    public int? RoamNumero { get; set; }

    public short? RoamInterno { get; set; }

    public short? RoamAnio { get; set; }

    public int? TomaConocimientoFecha { get; set; }

    public string? TomaConocimientoOrigen { get; set; }

    public string? EnViaPublica { get; set; }

    public string? TipoAccidente { get; set; }

    public string? Ocasion { get; set; }

    public string? Descripcion { get; set; }

    public int? SiniestroFecha { get; set; }

    public int? SiniestroHora { get; set; }

    public int? Fecha { get; set; }

    public int? Hora { get; set; }

    public string? HorarioJornada { get; set; }

    public string? TareaHabitual { get; set; }

    public string? HorarioRotativo { get; set; }

    public int? FechaInasistencia { get; set; }

    public int? AfiIngresoEmpresa { get; set; }

    public int? AfiIngresoEstablecimiento { get; set; }

    public double? AfiRemuneracion { get; set; }

    public string? AfiManoHabil { get; set; }

    public string? AfiTurnoHabitual { get; set; }

    public string? AfiJornadaHabitual { get; set; }

    public string? AfiSituacionContractual { get; set; }

    public int? AfiUltimoExamenPeriodico { get; set; }

    public int? AfiObraSocial { get; set; }

    public int? AfiPuestoTrabajoAct { get; set; }

    public int? AfiPuestoTrabajoActAntiguedad { get; set; }

    public int? AfiPuestoTrabajoAnt { get; set; }

    public int? AfiPuestoTrabajoAntAntiguedad { get; set; }

    public double? AfiCbu { get; set; }

    public int? AgenteMaterial { get; set; }

    public string? Diagnostico1 { get; set; }

    public string? Diagnostico2 { get; set; }

    public string? Diagnostico3 { get; set; }

    public int? NaturalezaLesion1 { get; set; }

    public int? NaturalezaLesion2 { get; set; }

    public int? NaturalezaLesion3 { get; set; }

    public string? AccidenteCalle { get; set; }

    public string? AccidenteNro { get; set; }

    public string? AccidentePiso { get; set; }

    public string? AccidenteDpto { get; set; }

    public string? AccidenteEntreCalle1 { get; set; }

    public string? AccidenteEntreCalle2 { get; set; }

    public string? AccidenteCodLocalidad { get; set; }

    public int? AccidenteCodPostal { get; set; }

    public int? ZonaCuerpo1 { get; set; }

    public int? ZonaCuerpo2 { get; set; }

    public int? ZonaCuerpo3 { get; set; }

    public int? PresentacionFecha { get; set; }

    public int? PresentacionHora { get; set; }

    public double? PresentacionDenuncianteCuil { get; set; }

    public string? PresentacionDenuncianteNombre { get; set; }

    public byte[]? PresentacionDenuncianteFirma { get; set; }

    public byte[]? PresentacionFormulario { get; set; }

    public string? Comentario { get; set; }

    public string? SiniestroCodigo { get; set; }

    public int? SiniestroFormaAccidente { get; set; }

    public int? CeseIltfecha { get; set; }

    public string? CeseIltmotivo { get; set; }

    public string? SecuelasIncapacitantes { get; set; }

    public int? IncapacidadLaboralPermanenteFecha { get; set; }

    public string? IncapacidadLaboralPermanenteTipo { get; set; }

    public double? IncapacidadLaboralPermanentePorcentaje { get; set; }

    public string? GranInvalidez { get; set; }

    public string? PatologiaTrazadora { get; set; }

    public int? DictamenFecha { get; set; }

    public string? ExpedienteNumero { get; set; }

    public int? ResolucionVencimiento { get; set; }

    public string? EstresPostraumatico { get; set; }

    public string? Estado { get; set; }

    public int? NotificacionRechazoFecha { get; set; }

    public string? NotificacionRechazoMotivo { get; set; }

    public int? CierreDenunciaFecha { get; set; }

    public int? TransitoriedadInicio { get; set; }

    public int? TransitoriedadCese { get; set; }

    public string? TransitoriedadCeseMotivo { get; set; }

    public int? AltaMedicaFechaEstimada { get; set; }

    public int? AltaMedicaFecha { get; set; }

    public string? Cronico { get; set; }

    public string? Recalificacion { get; set; }

    public string? Intercurrencia { get; set; }

    public double? IntercurrenciaNumeroAnterior { get; set; }

    public string? TratamientoPendiente { get; set; }

    public string? Especialidad1 { get; set; }

    public string? Especialidad2 { get; set; }

    public string? Especialidad3 { get; set; }

    public int? EpagenteCausante { get; set; }

    public int? EpmesesExposicion { get; set; }

    public string? EpexamenPeriodico { get; set; }

    public int? EpfechaUltimoExamen { get; set; }

    public int? EpfechaDiagnostico { get; set; }

    public string? EpcodigoExamenDeteccion { get; set; }

    public int? EpfechaDiagnostico1 { get; set; }

    public int? EpfechaDiagnostico2 { get; set; }

    public int? EpfechaDiagnostico3 { get; set; }

    public string? Eptipo { get; set; }

    public string? IndicadorPosibleFraude { get; set; }

    public float? PorcentajeReservaEstimada { get; set; }

    public int? OperadorInterno { get; set; }

    public string? FormaIngreso { get; set; }

    public DateTime? DefuncionFecha { get; set; }

    public DateTime? FechaAnulacion { get; set; }

    public string? UsuarioAnulacion { get; set; }

    public string? MotivoAnulacion { get; set; }

    [StringLength(2)]
    public string? PosibleRecupero { get; set; }

    [StringLength(500)]
    public string? ObservacionPosibleRecupero { get; set; }

    public float? PorcentajeReservaActuarial { get; set; }
}
