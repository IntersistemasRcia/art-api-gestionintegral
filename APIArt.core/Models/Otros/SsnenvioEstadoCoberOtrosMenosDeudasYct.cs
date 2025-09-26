using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioEstadoCoberOtrosMenosDeudasYct
{
    public int Interno { get; set; }

    public int? SsnenvEstCobInterno { get; set; }

    public int? SsnecomdcInterno { get; set; }

    public int? SsnestCobInterno { get; set; }

    public string? Concepto { get; set; }

    public decimal? ValorContable { get; set; }
}
