using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccContratistum
{
    public int Interno { get; set; }

    public int? EstablecimientoDeclaradoInterno { get; set; }

    public int? IdContratista { get; set; }

    public DateOnly? FechaInsert { get; set; }

    public double? Cuit { get; set; }

    public int? Ciiu { get; set; }

    public int? CantidadTrabajadores { get; set; }
}
