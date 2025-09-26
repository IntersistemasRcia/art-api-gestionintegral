using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class GestionMovimiento
{
    public int Interno { get; set; }

    public int InternoGestion { get; set; }

    public double? OperadorCuil { get; set; }

    public int? MovimientoFecha { get; set; }

    public int? MovimientoHora { get; set; }

    public int? NotificacionFecha { get; set; }

    public int? VencimientoFecha { get; set; }

    public string? Tipo { get; set; }

    public string? Caracteristica { get; set; }

    public string? Comentario { get; set; }
}
