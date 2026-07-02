using core.Models.Common;

namespace core.Vms;

public class UtilizacionVm : BaseModel
{
    public int? IdUtilizacion { get; set; }
    public DateTime? FechaInsert { get; set; }
}
