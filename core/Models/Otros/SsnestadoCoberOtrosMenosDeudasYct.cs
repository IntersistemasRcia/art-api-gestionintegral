using System;
using System.Collections.Generic;

namespace core.Models;

public partial class SsnestadoCoberOtrosMenosDeudasYct
{
    public int Interno { get; set; }

    public int? SsnestCobInterno { get; set; }

    public string? Concepto { get; set; }

    public decimal? ValorContable { get; set; }
}
