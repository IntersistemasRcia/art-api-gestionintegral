using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnestadoCober
{
    public int Interno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public decimal? PremCobrEvNoComp { get; set; }

    public decimal? PremCobrVidaNoComp { get; set; }

    public decimal? ExcInm { get; set; }

    public decimal? ExcPresHip { get; set; }

    public decimal? ExcPresPren { get; set; }
}
