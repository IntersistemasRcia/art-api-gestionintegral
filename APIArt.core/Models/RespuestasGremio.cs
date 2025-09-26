using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RespuestasGremio
{
    public int Interno { get; set; }

    public int? InternoRespuestaFormulario { get; set; }

    public int? Legajo { get; set; }

    public string? Nombre { get; set; }

    public string? EstadoAccion { get; set; }

    public int? EstadoFecha { get; set; }

    public string? EstadoSituacion { get; set; }

    public byte? BajaMotivo { get; set; }

    public int? Renglon { get; set; }
}
