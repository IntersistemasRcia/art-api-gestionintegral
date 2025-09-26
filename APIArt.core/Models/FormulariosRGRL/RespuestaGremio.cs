using APIArt.core.Models.Common;

namespace APIArt.core.Models.FormulariosRGRL;

public partial class RespuestaGremio : BaseModel
{
    public int? InternoRespuestaFormulario { get; set; }

    public RespuestaFormulario? RespuestaFormulario { get; set; }

    public int? Legajo { get; set; }

    public string? Nombre { get; set; }

    public string? EstadoAccion { get; set; }

    public int? EstadoFecha { get; set; }

    public string? EstadoSituacion { get; set; }

    public byte? BajaMotivo { get; set; }

    public int? Renglon { get; set; }
}
