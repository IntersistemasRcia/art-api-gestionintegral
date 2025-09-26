using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class CtaCtePago
{
    public int Interno { get; set; }

    public int InternoCtaCteProv { get; set; }

    public int InternoCtaCteTiposPago { get; set; }

    public string? Concepto { get; set; }

    public double Importe { get; set; }
}
