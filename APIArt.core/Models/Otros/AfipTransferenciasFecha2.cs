using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class AfipTransferenciasFecha2
{
    public int Interno { get; set; }

    public int? FechProc { get; set; }

    public string? Cod312 { get; set; }

    public double? Imp312 { get; set; }

    public string? Com { get; set; }

    public double? ImpCom { get; set; }

    public string? Gto { get; set; }

    public double? ImpGto { get; set; }

    public string? L51 { get; set; }

    public double? ImpL51 { get; set; }
}
