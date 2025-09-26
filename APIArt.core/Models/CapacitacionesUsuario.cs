using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class CapacitacionesUsuario
{
    public int CapacitacionesUsuariosId { get; set; }

    public long? Cuit { get; set; }

    public int? UsuariosWebId { get; set; }

    public int? CapacitacionesId { get; set; }

    public DateOnly? FechaEvaluacion { get; set; }

    public decimal? Calificacion { get; set; }

    public int? InternoEstablecimiento { get; set; }
}
