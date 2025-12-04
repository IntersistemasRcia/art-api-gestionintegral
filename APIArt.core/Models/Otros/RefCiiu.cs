using APIArt.core.Models.Common;
using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefCiiu : BaseModel
{
    public int? CiiuRev4 { get; set; }

    public string? DescripcionRev4 { get; set; }

    public string? DescripcionEquivalencia4 { get; set; }

    public int? Ciiurev2 { get; set; }

    public string? DescripcionRev2 { get; set; }

    public int? Codigo { get; set; }

    public double? Nivel1Fija { get; set; }

    public double? Nivel1Variable { get; set; }

    public double? Nivel2Fija { get; set; }

    public double? Nivel2Variable { get; set; }

    public double? Nivel3Fija { get; set; }

    public double? Nivel3Variable { get; set; }

    public double? Nivel4Fija { get; set; }

    public double? Nivel4Variable { get; set; }
}
