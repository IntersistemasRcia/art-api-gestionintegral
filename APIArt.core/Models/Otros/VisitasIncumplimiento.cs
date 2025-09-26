using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VisitasIncumplimiento
{
    public int Interno { get; set; }

    public int? VisitasInterno { get; set; }

    public double? EmpresaCuit { get; set; }

    public int? EstablecimientoNumero { get; set; }

    public int? MotivoInterno { get; set; }

    public DateOnly? NotificacionFecha { get; set; }

    public DateOnly? VerificacionFecha { get; set; }

    public DateOnly? RegularizacionFecha { get; set; }

    public DateOnly? RelevamientoFecha { get; set; }

    public string? Observaciones { get; set; }
}
