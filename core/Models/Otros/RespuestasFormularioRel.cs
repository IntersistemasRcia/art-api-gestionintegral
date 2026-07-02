using core.Models.Common;

namespace core.Models;

public partial class RespuestasFormularioRel : BaseModel
{
    public int? InternoRespuestaFormularioOriginal { get; set; }

    public int? InternoRespuestaFormularioNuevo { get; set; }
}
