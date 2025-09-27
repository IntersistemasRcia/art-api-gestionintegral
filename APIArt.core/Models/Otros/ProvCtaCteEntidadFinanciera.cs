using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ProvCtaCteEntidadFinanciera
{
    public int Interno { get; set; }

    public int? RefProvEntidadFinancieraInterno { get; set; }

    public int? ProvOrdenPagoDetalleInterno { get; set; }

    public string? OrigenTipo { get; set; }

    public string? DestinoTipo { get; set; }

    public string? Cbu { get; set; }

    public int? CuentaNumero { get; set; }

    public string? Observaciones { get; set; }
}
