using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class XDeterminativa
{
    public double? Cuit { get; set; }

    public int? Periodo { get; set; }

    public string? OrigRect { get; set; }

    public short? SecOblig { get; set; }
}
