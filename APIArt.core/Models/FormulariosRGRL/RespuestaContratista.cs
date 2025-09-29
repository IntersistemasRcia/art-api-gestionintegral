using APIArt.core.Models.Common;

namespace APIArt.core.Models.FormulariosRGRL;

public partial class RespuestaContratista : BaseModel
{
    public int? InternoRespuestaFormulario { get; set; }

    public double? CUIT { get; set; }

    public string? Contratista { get; set; }

    public string? EstadoAccion { get; set; }

    public int? EstadoFecha { get; set; }

    public string? EstadoSituacion { get; set; }

    public byte? BajaMotivo { get; set; }

    public int? Renglon { get; set; }
}
