using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefProveedor
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public int? Codigo { get; set; }

    public string? Cbu { get; set; }

    public int? RefProvSituacionIva { get; set; }

    public int? RefProveedorRubroInterno { get; set; }

    public int? RefProvFormasPagoInternoPreferida { get; set; }

    public int? ToleranciaVencimientoDias { get; set; }

    public string? Observaciones { get; set; }
}
