using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccProveedor
{
    public int Interno { get; set; }

    public int? SustanciaInterno { get; set; }

    public int? IdProveedor { get; set; }

    public double? Cuit { get; set; }

    public string? NombreComercial { get; set; }

    public DateOnly? FechaInsert { get; set; }
}
