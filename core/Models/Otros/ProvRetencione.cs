using System;
using System.Collections.Generic;

namespace core.Models;

public partial class ProvRetencione
{
    public int Interno { get; set; }

    public int? ProvOrdenPagoInterno { get; set; }

    public int? RefTiposRetencionInterno { get; set; }

    public double? Importe { get; set; }

    public string? Observaciones { get; set; }
}
