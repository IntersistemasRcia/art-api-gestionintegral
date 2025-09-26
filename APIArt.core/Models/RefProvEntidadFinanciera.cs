using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefProvEntidadFinanciera
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public string? Observaciones { get; set; }
}
