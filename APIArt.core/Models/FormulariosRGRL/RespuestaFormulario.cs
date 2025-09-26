using APIArt.core.Models.Common;
using System;
using System.Collections.Generic;

namespace APIArt.core.Models.FormulariosRGRL;

public partial class RespuestaFormulario : BaseModel
{
    public int? InternoFormulario { get; set; }

    public Formulario? Formularios { get; set; }

    public int? InternoEstablecimiento { get; set; }

    public DateTime? CreacionFechaHora { get; set; }

    public DateTime? CompletadoFechaHora { get; set; }

    public DateTime? NotificacionFecha { get; set; }

    public int? InternoPresentacion { get; set; }

    public DateTime? FechaSrt { get; set; }

    public List<RespuestaCuestionario>? RespuestasCuestionario { get; set; } = new ();

    public List<RespuestaGremio>? RespuestasGremio { get; set; } = new();

    public List<RespuestaContratista>? RespuestasContratista { get; set; } = new();

    public List<RespuestaResponsable>? RespuestasResponsable { get; set; } = new();
}
