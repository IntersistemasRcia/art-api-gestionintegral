using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ProvComprobanteDetalle
{
    public int Interno { get; set; }

    public int? ProvComprobanteInterno { get; set; }

    public int? Secuencia { get; set; }

    public string? Descripcion { get; set; }

    public int? RefProvConceptosInterno { get; set; }

    public int? Cantidad { get; set; }

    public double? ImporteGravado { get; set; }

    public double? ImporteNoGravado { get; set; }

    public double? ImporteIva { get; set; }

    public double? ImporteTotal { get; set; }

    public string? Observaciones { get; set; }
}
