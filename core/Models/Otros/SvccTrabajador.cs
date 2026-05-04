using System;
using System.Collections.Generic;
using core.Models.Common;

namespace core.Models;

public partial class SvccTrabajador : BaseModel
{
    public double? EmpleadorCuit { get; set; }

    public int? EstablecimientoDeclaradoInterno { get; set; }

    public int? IdTrabajador { get; set; }

    public double? Cuil { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }

    public DateOnly? FechaIngreso { get; set; }

    public int? PresentacionInterno { get; set; }

    public DateOnly? FechaInsert { get; set; }
}
