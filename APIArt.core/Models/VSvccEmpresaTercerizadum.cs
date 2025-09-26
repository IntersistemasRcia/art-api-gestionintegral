using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSvccEmpresaTercerizadum
{
    public int Interno { get; set; }

    public double? EmpleadorCuit { get; set; }

    public int? IdEmpresaTercerizada { get; set; }

    public DateOnly? FechaInsert { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }

    public double? Cuit { get; set; }

    public int? Ciiu { get; set; }

    public int? CantidadTrabajadores { get; set; }

    public int? PresentacionInterno { get; set; }

    public string? RefEstDescripcion { get; set; }
}
