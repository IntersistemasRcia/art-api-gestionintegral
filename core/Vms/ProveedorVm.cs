using core.Models.Common;

namespace core.Vms;

public class ProveedorVm : BaseModel
{
    public int? IdProveedor { get; set; }
    public DateTime? FechaInsert { get; set; }
}

public class CompradorVm : BaseModel
{
    public int? IdComprador { get; set; }
    public DateTime? FechaInsert { get; set; }
}

public class EstudioAmbientalVm : BaseModel
{
    public int? IdEstudio { get; set; }
    public DateTime? FechaInsert { get; set; }
}

public class EstudioBiologicoVm : BaseModel
{
    public int? IdEstudio { get; set; }
    public DateTime? FechaInsert { get; set; }
}
