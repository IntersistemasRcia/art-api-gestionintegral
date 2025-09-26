using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ProvOrdenPago
{
    public int Interno { get; set; }

    public int? Fecha { get; set; }

    public double? ImporteTotal { get; set; }

    public string? Observaciones { get; set; }

    public int? RefProveedorInterno { get; set; }
}
