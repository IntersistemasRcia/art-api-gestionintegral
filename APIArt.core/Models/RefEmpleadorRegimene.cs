using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefEmpleadorRegimene
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public string? TipoRegimen { get; set; }
}
