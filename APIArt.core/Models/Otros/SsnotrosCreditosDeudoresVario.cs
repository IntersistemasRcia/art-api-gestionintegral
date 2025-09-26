using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnotrosCreditosDeudoresVario
{
    public int Interno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public string? Concepto { get; set; }

    public decimal? ValorContable { get; set; }

    public decimal? PrevisionIncobrable { get; set; }
}
