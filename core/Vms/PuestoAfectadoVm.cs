using core.Models.Common;

namespace core.Vms;

public class PuestoAfectadoVm : BaseModel
{
    public int? IdPuesto { get; set; }
    public DateTime? FechaInsert { get; set; }
    public IReadOnlyList<MedidaPreventivaVm>? MedidasPreventivasDelPuesto { get; set; }
    public IReadOnlyList<ElementoProteccionVm>? ElementosProteccionPersonal { get; set; }
}

public class MedidaPreventivaVm : BaseModel
{
    public int? IdMedida { get; set; }
    public DateTime? FechaInsert { get; set; }
}

public class ElementoProteccionVm : BaseModel
{
    public int? IdElemento { get; set; }
    public DateTime? FechaInsert { get; set; }
}
