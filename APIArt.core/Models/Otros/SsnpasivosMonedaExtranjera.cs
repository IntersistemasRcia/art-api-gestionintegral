using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnpasivosMonedaExtranjera
{
    public int Interno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsncpmeInterno { get; set; }

    public int? SsnsubRamInterno { get; set; }

    public int? SsnmonInterno { get; set; }

    public decimal? SaldoMonedaOri { get; set; }

    public decimal? SaldoPesos { get; set; }

    public string? PlanEs { get; set; }
}
