using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ProvOrdenPagoDetalle
{
    public int Interno { get; set; }

    public int? ProvOrdenPagoInterno { get; set; }

    public int? Fecha { get; set; }

    public double? Importe { get; set; }

    public int? RefFormaPagoInterno { get; set; }

    public string? Numero { get; set; }

    public int? ChequeNroSerie { get; set; }

    public int? ChequeCobroFecha { get; set; }

    public int? ChequeVencimientoFecha { get; set; }

    public string? Observaciones { get; set; }

    public int? ProvCajaMovimientoInterno { get; set; }
}
