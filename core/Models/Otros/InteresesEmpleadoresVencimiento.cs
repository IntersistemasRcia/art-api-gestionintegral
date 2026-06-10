using core.Models.Common;

namespace core.Models;

public class InteresesEmpleadoresVencimiento : AuditableModel
{
    public int? Periodo { get; set; }

    public DateOnly? Vencimiento0a3 { get; set; }

    public DateOnly? Vencimiento4a6 { get; set; }

    public DateOnly? Vencimiento7a9 { get; set; }
}
