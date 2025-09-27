using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ProvCajaProceso
{
    public int Interno { get; set; }

    public int? RefProvCajaInterno { get; set; }

    public DateTime? FechaHora { get; set; }

    public string? Tipo { get; set; }

    public string? Observaciones { get; set; }
}
