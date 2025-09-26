using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioPremiosCobrarRa
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public string? AsegCedente { get; set; }

    public int? SsnprCoRaInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsnaseInterno { get; set; }

    public decimal? PremiosAcobRa { get; set; }

    public decimal? IntAdevRa { get; set; }

    public decimal? PrevIncobRa { get; set; }

    public decimal? DeudasAsegRa { get; set; }
}
