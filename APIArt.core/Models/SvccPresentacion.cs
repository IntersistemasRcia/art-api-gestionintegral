using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccPresentacion
{
    public int Interno { get; set; }

    public double? EmpleadorCuit { get; set; }

    public int? IdPresentacion { get; set; }

    public int? NumeroDePoliza { get; set; }

    public int? IdMotivo { get; set; }

    public int? IdProgramaMuestra { get; set; }

    public int? Version { get; set; }

    public DateOnly? PresentacionFecha { get; set; }

    public DateOnly? ConsolidacionFecha { get; set; }

    public string? Observaciones { get; set; }

    public DateOnly? FechaInsert { get; set; }
}
