using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class InvestigacionAtentrevista
{
    public int Interno { get; set; }

    public int? InvestigacionAtinterno { get; set; }

    public string? Tipo { get; set; }

    public string? ApeNom { get; set; }

    public double? Cuil { get; set; }

    public string? Cargo { get; set; }

    public DateOnly? FechaEntrevista { get; set; }
}
