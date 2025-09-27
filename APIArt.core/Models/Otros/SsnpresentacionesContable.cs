using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnpresentacionesContable
{
    public int Interno { get; set; }

    public string? CodigoCompania { get; set; }

    public string? TipoEntrega { get; set; }

    public int? Cronograma { get; set; }
}
