using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RespuestasCuestionario
{
    public int Interno { get; set; }

    public int? InternoCuestionario { get; set; }

    public int? InternoRespuestaFormulario { get; set; }

    public string? Respuesta { get; set; }

    public int? FechaRegularizacion { get; set; }

    public string? Observaciones { get; set; }

    public string? EstadoAccion { get; set; }

    public int? EstadoFecha { get; set; }

    public string? EstadoSituacion { get; set; }

    public byte? BajaMotivo { get; set; }
}
