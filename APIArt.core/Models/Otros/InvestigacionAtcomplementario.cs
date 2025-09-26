using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class InvestigacionAtcomplementario
{
    public int Interno { get; set; }

    public int? InvestigacionAtinterno { get; set; }

    public string? ApeNom { get; set; }

    public double? Cuil { get; set; }

    public string? LesionTipo { get; set; }

    public int? Roamnumero { get; set; }

    public short? Roamanio { get; set; }
}
