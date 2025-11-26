using APIArt.core.Models.Common;

namespace APIArt.core.Models;

public partial class EmpleadorTrabajador : BaseModel
{
    public double CUIT { get; set; }    

    public double CUIL { get; set; }

    public int Periodo { get; set; }

    public string OrigenTipo { get; set; } = null!;

    public int? OrigenInterno { get; set; }

    public DateTime? AltaFechaHora { get; set; }
}
