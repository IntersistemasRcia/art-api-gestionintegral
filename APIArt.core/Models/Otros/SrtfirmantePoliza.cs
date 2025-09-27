using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtfirmantePoliza
{
    public int SrtfirmantePolizaInterno { get; set; }

    public double? Cuil { get; set; }

    public string? Denominacion { get; set; }

    public int? ReferenteDatosInterno { get; set; }
}
