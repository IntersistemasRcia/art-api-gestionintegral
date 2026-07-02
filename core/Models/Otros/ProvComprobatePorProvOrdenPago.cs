using System;
using System.Collections.Generic;

namespace core.Models;

public partial class ProvComprobatePorProvOrdenPago
{
    public int Interno { get; set; }

    public int? ProvOrdenPagoInterno { get; set; }

    public int? ProvComprobanteInterno { get; set; }

    public double? ImporteSaldado { get; set; }

    public string? Observaciones { get; set; }
}
