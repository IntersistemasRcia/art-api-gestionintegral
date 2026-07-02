using System;
using System.Collections.Generic;

namespace core.Models;

public partial class ProvCajaProcesoPago
{
    public int Interno { get; set; }

    public int? RefFormaPagoInterno { get; set; }

    public int? ProvCajaProcesoInterno { get; set; }

    public double? Importe { get; set; }

    public string? Observaciones { get; set; }
}
