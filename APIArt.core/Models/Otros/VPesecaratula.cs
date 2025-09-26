using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VPesecaratula
{
    public int Interno { get; set; }

    public int? CasoNumero { get; set; }

    public long? EmpleadorCuit { get; set; }

    public string? EmpleadorRazonSocial { get; set; }

    public int? EmpleadorPolizaNumero { get; set; }

    public string? EmpleadorTelefono { get; set; }

    public string? EmpleadorCorreo { get; set; }

    public int? MuestraNumero { get; set; }

    public DateOnly? NotificacionMuestraSrt { get; set; }

    public DateOnly? NotificacionEmpleador { get; set; }

    public DateOnly? AlertaNotificacionEmpleador { get; set; }

    public DateOnly? AlertaIgeempleador { get; set; }

    public DateOnly? AlertaPrs { get; set; }

    public DateOnly? AlertaNotificacionSrt { get; set; }

    public DateOnly? AlertaIgesrt { get; set; }

    public DateOnly? AlertaPrssrt { get; set; }

    public byte? ExclusionSolicitudMotivoCodigo { get; set; }

    public DateOnly? ExclusionAlerta { get; set; }

    public string? ExclusionObservaciones { get; set; }

    public int? PrimerVencimientoDiasHabiles { get; set; }
}
