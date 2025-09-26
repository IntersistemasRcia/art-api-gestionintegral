using APIArt.core.Models.Common;

namespace APIArt.core.Models.FormulariosRGRL;

public partial class RespuestaCuestionario : BaseModel
{    
    public int? InternoCuestionario { get; set; }

    public Cuestionario? Cuestionario { get; set; }

    public int? InternoRespuestaFormulario { get; set; }

    public RespuestaFormulario? RespuestasFormulario { get; set; }

    public string? Respuesta { get; set; }

    public int? FechaRegularizacion { get; set; }

    public string? Observaciones { get; set; }

    public string? EstadoAccion { get; set; }

    public int? EstadoFecha { get; set; }

    public string? EstadoSituacion { get; set; }

    public byte? BajaMotivo { get; set; }
}
