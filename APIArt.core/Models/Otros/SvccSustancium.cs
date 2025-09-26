using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccSustancium
{
    public int Interno { get; set; }

    public double? EmpleadorCuit { get; set; }

    public int? IdSustanciaDeclarada { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }

    public int? IdSustancia { get; set; }

    public string? NombreComercial { get; set; }

    public double? CantidadAnual { get; set; }

    public int? IdUnidadDeMedida { get; set; }

    public int? PresentacionInterno { get; set; }

    public DateOnly? FechaInsert { get; set; }
}
