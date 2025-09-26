using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioPasivosMonedaExtranjera
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public string? ConceptoPcu { get; set; }

    public string? SubRamo { get; set; }

    public string? Moneda { get; set; }

    public int? SsnpaMoExInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsncpmeInterno { get; set; }

    public int? SsnsubRamInterno { get; set; }

    public int? SsnmonInterno { get; set; }

    public decimal? SaldoMonedaOri { get; set; }

    public decimal? SaldoPesos { get; set; }

    public string? PlanEs { get; set; }
}
