using core.Models.Common;

namespace core.Vms;

public class EquipoRadiologicoVm : BaseModel
{
    public int? IdEquipo { get; set; }
    public DateTime? FechaInsert { get; set; }
    public DosimetriaVm? Dosimetria { get; set; }
    public IReadOnlyList<ResponsableUsoVm>? ResponsablesDeUso { get; set; }
    public IReadOnlyList<ResponsableInstalacionVm>? ResponsablesDeInstalacion { get; set; }
    public IReadOnlyList<EncargadoProteccionVm>? EncargadosDeProteccionRadiologica { get; set; }
}

public class DosimetriaVm : BaseModel
{
    public int? IdDosimetria { get; set; }
    public DateTime? FechaInsert { get; set; }
}

public class ResponsableUsoVm : BaseModel
{
    public int? IdResponsable { get; set; }
    public DateTime? FechaInsert { get; set; }
}

public class ResponsableInstalacionVm : BaseModel
{
    public int? IdResponsable { get; set; }
    public DateTime? FechaInsert { get; set; }
}

public class EncargadoProteccionVm : BaseModel
{
    public int? IdEncargado { get; set; }
    public DateTime? FechaInsert { get; set; }
}
