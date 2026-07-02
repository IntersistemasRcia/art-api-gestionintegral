using core.Models.Common;

namespace core.Vms;

public class TrabajadorVm : BaseModel
{
    public int? PresentacionInterno { get; set; }

    public double? EmpleadorCUIT { get; set; }

    public double? Cuil { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }

    public int? IdActividad { get; set; }

    public int? IdPuesto { get; set; }

    public int? IdRamo { get; set; }

    public int? IdCategoria { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaEgreso { get; set; }

    public IReadOnlyList<ActividadVm>? Actividades { get; set; }
}

public class ActividadVm : BaseModel
{
    public int? IdActividad { get; set; }

    public int? IdPuesto { get; set; }

    public int? IdRamo { get; set; }

    public int? IdCategoria { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaEgreso { get; set; }

    public IReadOnlyList<ExamenMedicoVm>? ExamenesMedicos { get; set; }
}

public class ExamenMedicoVm : BaseModel
{
    public int? IdExamen { get; set; }

    public DateTime? FechaExamen { get; set; }

    public int? IdConclusion { get; set; }
}
