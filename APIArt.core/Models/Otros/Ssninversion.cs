using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Ssninversion
{
    public int Interno { get; set; }

    public string? TipoEntrega { get; set; }

    public int? Cronograma { get; set; }

    public short? CodigoCompania { get; set; }
}
