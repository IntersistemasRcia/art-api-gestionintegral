using APIArt.core.Models.Common;

namespace APIArt.core.Models.FormulariosRGRL;

public partial class RespuestaFormulario : BaseModel
{
    public int? InternoFormulario { get; set; }

    public Formulario? Formulario { get; set; }

    public int? InternoEstablecimiento { get; set; }

    public RefEstablecimiento? RefEstablecimiento { get; set; }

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
