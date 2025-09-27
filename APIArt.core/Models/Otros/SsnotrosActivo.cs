using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnotrosActivo
{
    public int Interno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsnotAcDeInterno { get; set; }

    public decimal? VoantReexpresado { get; set; }

    public decimal? Altas { get; set; }

    public decimal? Bajas { get; set; }

    public decimal? AaantReexpresadas { get; set; }

    public decimal? DepsPeriodo { get; set; }

    public decimal? DepsBajas { get; set; }
}
