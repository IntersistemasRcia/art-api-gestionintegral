using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Presentacione
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public string? Nombre { get; set; }

    public string? Estado { get; set; }

    public string? Tipo { get; set; }

    public DateTime? FechaHoraGeneracion { get; set; }

    public int? CantidadEstablecimientos { get; set; }
}
