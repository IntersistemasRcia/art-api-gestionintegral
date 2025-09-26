using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VAfipTransferencia
{
    public double? CuitContribuyente { get; set; }

    public int? Periodo { get; set; }

    public string? CodConcepto { get; set; }

    public double? Importe { get; set; }

    public string? IndDbCr { get; set; }

    public double? ImporteSigno { get; set; }
}
