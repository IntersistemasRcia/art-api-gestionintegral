using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VDemandasJudiciale
{
    public int Interno { get; set; }

    public int? DenunciaInterno { get; set; }

    public string? CoberturaPmi { get; set; }

    public string? CasoDudoso { get; set; }

    public string? SiniestroRechazado { get; set; }

    public string? SiniestroAlta { get; set; }

    public string? AccidentePrevio { get; set; }

    public string? MediacionConciliada { get; set; }

    public string? DocumentacionTipo { get; set; }

    public DateTime? IngresoFechaHora { get; set; }

    public DateTime? UltimaModificacionFechaHora { get; set; }

    public string? NotiSrtanexoArchivos { get; set; }

    public DateOnly? NotiSrtanexoArchivosFecha { get; set; }

    public DateOnly? NotiSrtanexoArchivosPlazo { get; set; }

    public string? NotiSrtcargaDatosSistema { get; set; }

    public DateOnly? NotiSrtcargaDatosSistemaFecha { get; set; }

    public DateOnly? NotiSrtcargaDatosSistemaPlazo { get; set; }

    public string? NotiSrtcargaProfesionalesIntervinientes { get; set; }

    public DateOnly? NotiSrtcargaProfesionalesIntervinientesFecha { get; set; }

    public DateOnly? NotiSrtcargaProfesionalesIntervinientesPlazo { get; set; }

    public string? NotiSrtcargarDatosObligatoriosDiferibles { get; set; }

    public DateOnly? NotiSrtcargarDatosObligatoriosDiferiblesFecha { get; set; }

    public DateOnly? NotiSrtcargarDatosObligatoriosDiferiblesPlazo { get; set; }

    public string? NotiSrtcambiaLetradoPerito { get; set; }

    public DateOnly? NotiSrtcambiaLetradoPeritoFecha { get; set; }

    public DateOnly? NotiSrtcambiaLetradoPeritoPlazo { get; set; }

    public string? NotiSrtinformarDictamen { get; set; }

    public DateOnly? NotiSrtinformarDictamenFecha { get; set; }

    public DateOnly? NotiSrtinformarDictamenPlazo { get; set; }

    public string? AltaProfMediacionPrevia { get; set; }

    public DateOnly? AltaProfMediacionPreviaFecha { get; set; }

    public DateOnly? AltaProfMediacionPreviaPlazo { get; set; }

    public DateOnly? IngresoManualFecha { get; set; }

    public DateOnly? RecepcionFecha { get; set; }

    public bool? SiniSinAltaRegistroMediacionRaj { get; set; }

    public bool? SiniSinAltaValiadarSistGestLitigio { get; set; }

    public bool? AsignNroJuicioValiadarSistGestLitigio { get; set; }

    public bool? AsignNroJuicioConcluirAltaLitigio { get; set; }

    public bool? AsignNroJuicioVerifConsigNroJuicio { get; set; }

    public bool? RubricadoAsentarMediacionRaj { get; set; }

    public bool? RubricadoAsentarDatosSegunRaj { get; set; }

    public string? NotiSrtinformarActuacionJudicial { get; set; }

    public int? DemJudActJudInterno { get; set; }

    public string? DemJudActJudExpedienteNro { get; set; }

    public int? DenInterno { get; set; }

    public int? DenDenunciaNro { get; set; }

    public double? DenSiniestroNro { get; set; }

    public string? DenSiniestroTipo { get; set; }

    public double? DenAfiCuil { get; set; }

    public string? DenAfiNombre { get; set; }

    public double? DenEmpCuit { get; set; }

    public string? DenEmpRazonSocial { get; set; }

    public int? DenSinInterno { get; set; }

    public int? DenSinAltaMedicaFecha { get; set; }

    public int? DenSinSiniestroFecha { get; set; }

    public DateOnly? ProximoPlazo { get; set; }

    public int Prioridad { get; set; }
}
