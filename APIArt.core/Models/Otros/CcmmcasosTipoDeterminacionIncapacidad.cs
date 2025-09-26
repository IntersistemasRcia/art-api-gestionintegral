using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class CcmmcasosTipoDeterminacionIncapacidad
{
    public int Interno { get; set; }

    public int CcmmcasosInterno { get; set; }

    public DateOnly? AltaMedicaFecha { get; set; }

    public DateOnly? DefuncionFecha { get; set; }

    public DateOnly? InicioFecha { get; set; }

    public DateOnly? AudMediInformeCasoFecha { get; set; }

    public DateTime? AudMediFechaHora { get; set; }

    public DateOnly? AudMediNotificacionTrabajador { get; set; }

    public DateOnly? AudMediNotificacionEmpleador { get; set; }

    public string? AudMediPeritoMedicoApellido { get; set; }

    public string? AudMediPeritoMedicoNombre { get; set; }

    public DateOnly? PruAlegNotificacionFecha { get; set; }

    public DateOnly? PruAlegPlazoFecha { get; set; }

    public DateOnly? DicMediDictamenFecha { get; set; }

    public double? DicMediPorcentajeIncapacidad { get; set; }

    public double? DicMediGrado { get; set; }

    public string? DicMediCaracter { get; set; }

    public string? DicMediContinuarPrestaciones { get; set; }

    public string? DicMediInterponerRecurso { get; set; }

    public DateOnly? DicMediInterponerRecursoFecha { get; set; }

    public string? DicMediResuelveCmj { get; set; }

    public DateTime? AudHomoFechaHora { get; set; }

    public string? AudHomoAccesoAudiencia { get; set; }

    public string? AudHomoRealizadaApellidoNombre { get; set; }

    public double? AudHomoRealizadaCuil { get; set; }

    public string? AudHomoRealizadaDomicilioElectronico { get; set; }

    public string? AudHomoRealizadaTelefono { get; set; }

    public string? AudHomoNoRealizadaMotivo { get; set; }

    public DateOnly? AudHomoApelacionNotificacionDisposicionFecha { get; set; }

    public string? AudHomoApelacion { get; set; }

    public string? AudHomoApelacionQuienApela { get; set; }

    public string? AudHomoApelacionAnteQuien { get; set; }

    public DateOnly? AudHomoApelacionPlazo15DiasFecha { get; set; }

    public DateOnly? PagIndeNotificacionFecha { get; set; }

    public DateOnly? PagIndeAlertaPagoFecha { get; set; }

    public DateOnly? PagIndePagoFecha { get; set; }

    public double? RequerimientoNumero { get; set; }

    public double? ExpedienteNumero { get; set; }

    public DateOnly? RequerimientoFecha { get; set; }

    public DateOnly? VencimientoFecha { get; set; }
}
