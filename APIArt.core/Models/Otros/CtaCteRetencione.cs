using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class CtaCteRetencione
{
    public int Interno { get; set; }

    public int InternoCtaCteProv { get; set; }

    public int InternoCtaCteTiposRetencion { get; set; }

    public string? Concepto { get; set; }

    public double Importe { get; set; }
}
