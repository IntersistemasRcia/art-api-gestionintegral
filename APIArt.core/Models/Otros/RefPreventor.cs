using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefPreventor
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public string? EsCapitadora { get; set; }

    public string? Comentario { get; set; }
}
