using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefEvolucionFfep
{
    public int Interno { get; set; }

    public DateOnly? Desde { get; set; }

    public DateOnly? Hasta { get; set; }

    public double? Importe { get; set; }

    public string? Observaciones { get; set; }

    public string? Regimen { get; set; }
}
