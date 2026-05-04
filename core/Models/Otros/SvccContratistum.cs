using System;
using System.Collections.Generic;
using core.Models.Common;

namespace core.Models;

public partial class SvccContratistum : BaseModel
{
    public int? EstablecimientoDeclaradoInterno { get; set; }

    public int? IdContratista { get; set; }

    public DateOnly? FechaInsert { get; set; }

    public double? Cuit { get; set; }

    public int? Ciiu { get; set; }

    public int? CantidadTrabajadores { get; set; }
}
