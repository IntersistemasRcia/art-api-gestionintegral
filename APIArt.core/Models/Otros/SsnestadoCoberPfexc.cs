using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnestadoCoberPfexc
{
    public int Interno { get; set; }

    public int? SsnestCobInterno { get; set; }

    public int? SsnbanInterno { get; set; }

    public decimal? ValorContable { get; set; }

    public int? SsntipExcInterno { get; set; }

    public decimal? PremCobrEvNoComp { get; set; }
}
