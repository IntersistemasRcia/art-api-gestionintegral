using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccTrabajador
{
    public int Interno { get; set; }

    public double? EmpleadorCuit { get; set; }

    public int? EstablecimientoDeclaradoInterno { get; set; }

    public int? IdTrabajador { get; set; }

    public double? Cuil { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }

    public DateOnly? FechaIngreso { get; set; }

    public int? PresentacionInterno { get; set; }

    public DateOnly? FechaInsert { get; set; }
}
