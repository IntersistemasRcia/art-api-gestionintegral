using core.Models.Common;

namespace core.Models;

public partial class VSiniestrosEmpleadorInstancia : BaseModel
{
    public double? DenunciaNro { get; set; }

    public DateTime? FechaHoraInstancia { get; set; }

    public string? TipoInstancia { get; set; }

    public string? ComentarioInstancia { get; set; }

    public string? EstadoInstancia { get; set; }

    public DateTime? ProximoControlMedicoFechaHora { get; set; }
}
