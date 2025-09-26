using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefProvFormaPago
{
    public int Interno { get; set; }

    public string? Descripcion { get; set; }

    public int? RefProvMonedaInterno { get; set; }

    public string? Observaciones { get; set; }
}
