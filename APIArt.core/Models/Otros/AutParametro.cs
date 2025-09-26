using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class AutParametro
{
    public int Interno { get; set; }

    public int? Parametro { get; set; }

    public double? Cuit { get; set; }

    public DateTime? Fecha { get; set; }
}
