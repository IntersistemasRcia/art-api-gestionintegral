using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioBienesUso
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public string? CodigoAfectacion { get; set; }

    public int? SsnbieUsoInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsnbiUsDeInterno { get; set; }

    public decimal? VoantReexpresado { get; set; }

    public decimal? Altas { get; set; }

    public decimal? Bajas { get; set; }

    public decimal? AaantReexpresadas { get; set; }

    public decimal? DepsPeriodo { get; set; }

    public decimal? DepsBajas { get; set; }

    public string? DominioRodado { get; set; }

    public int? SsnafeInterno { get; set; }
}
