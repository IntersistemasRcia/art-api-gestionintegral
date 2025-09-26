using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RespuestasContratistum
{
    public int Interno { get; set; }

    public int? InternoRespuestaFormulario { get; set; }

    public double? Cuit { get; set; }

    public string? Contratista { get; set; }

    public string? EstadoAccion { get; set; }

    public int? EstadoFecha { get; set; }

    public string? EstadoSituacion { get; set; }

    public byte? BajaMotivo { get; set; }

    public int? Renglon { get; set; }
}
