using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioEstadoCober
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public int? SsnestCobInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public decimal? PremCobrEvNoComp { get; set; }

    public decimal? PremCobrVidaNoComp { get; set; }

    public decimal? ExcInm { get; set; }

    public decimal? ExcPresHip { get; set; }

    public decimal? ExcPresPren { get; set; }
}
