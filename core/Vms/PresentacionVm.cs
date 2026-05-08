using core.Models.Common;

namespace core.Vms;

public class PresentacionVm : BaseModel
{
    public double? EmpleadorCuit { get; set; }

    public string? EmpleadorRazonSocial { get; set; }

    public int? IdPresentacion { get; set; }

    public int? NumeroDePoliza { get; set; }

    public int? IdMotivo { get; set; }

    public int? IdProgramaMuestra { get; set; }

    public int? Version { get; set; }

    public DateOnly? PresentacionFecha { get; set; }

    public DateOnly? ConsolidacionFecha { get; set; }

    public string? Observaciones { get; set; }

    public DateOnly? FechaInsert { get; set; }

    public string? ConstanciaGUID { get; set; }

    public byte[]? ConstanciaArchivo { get; set; }
}
