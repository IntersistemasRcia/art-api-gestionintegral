using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioEstadoCoberPfexc
{
    public int Interno { get; set; }

    public int? SsnenvEstCobInterno { get; set; }

    public string? CodBanco { get; set; }

    public string? TipoExceso { get; set; }

    public int? SsnecpfeInterno { get; set; }

    public int? SsnestCobInterno { get; set; }

    public int? SsnbanInterno { get; set; }

    public decimal? ValorContable { get; set; }

    public int? SsntipExcInterno { get; set; }

    public decimal? PremCobrEvNoComp { get; set; }
}
