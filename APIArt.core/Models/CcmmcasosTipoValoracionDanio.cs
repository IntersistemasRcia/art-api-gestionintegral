using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class CcmmcasosTipoValoracionDanio
{
    public int Interno { get; set; }

    public int CcmmcasosInterno { get; set; }

    public DateOnly? AltaMedicaFecha { get; set; }

    public DateOnly? DefuncionFecha { get; set; }

    public DateOnly? InicioFecha { get; set; }

    public DateOnly? FinalizadoFecha { get; set; }

    public double? Ilp1 { get; set; }

    public double? Ilp { get; set; }

    public int? CalculoAnticipado { get; set; }

    public double? MontoIndemnizatorio { get; set; }

    public DateOnly? Plazo20Fecha { get; set; }

    public DateOnly? Plazo30Fecha { get; set; }

    public DateOnly? JunMediFecha { get; set; }

    public string? JunMediLetrado { get; set; }

    public string? JunMediAcuerdo { get; set; }

    public string? JunMediObservaciones { get; set; }

    public DateTime? AudMediFechaHora { get; set; }

    public DateTime? AudHomoFechaHora { get; set; }

    public double? AudHomoMontoHomologado { get; set; }

    public string? AudHomoApoderadoInterviniente { get; set; }

    public string? AudHomoAccesoAudiencia { get; set; }

    public DateOnly? AudHomoAlertaApoderadoFecha { get; set; }

    public string? AudHomoHomologado { get; set; }

    public DateOnly? AcuHomoNotificacionFecha { get; set; }

    public DateOnly? AcuHomoPagoFecha { get; set; }

    public DateOnly? AcuHomoPagoAlertaFecha { get; set; }

    public DateOnly? AcuHomoJuicioInicioFecha { get; set; }

    public string? AcuHomoJuicioExpediente { get; set; }
}
