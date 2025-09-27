using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ProvCtaCteProveedor
{
    public int Interno { get; set; }

    public int? RefProveedorInterno { get; set; }

    public int? ProvOrdenPagoInterno { get; set; }

    public int? ProvComprobanteInterno { get; set; }
}
