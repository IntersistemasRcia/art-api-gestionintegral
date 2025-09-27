using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtcomercializadorAdicionalPoliza
{
    public int SrtcomercializadorAdicionalPolizaInterno { get; set; }

    public int? SrtpolizaInterno { get; set; }

    public int? SrtcomercializadorInterno { get; set; }

    public double? Participacion { get; set; }
}
