using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefPreventorZona
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public int? Zona { get; set; }

    public string? Tipo { get; set; }

    public int? FechaAnulacion { get; set; }
}
