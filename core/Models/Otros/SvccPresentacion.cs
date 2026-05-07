using core.Models.Common;

namespace core.Models;

public partial class SvccPresentacion : BaseModel
{
    public double? EmpleadorCuit { get; set; }

    public int? IdPresentacion { get; set; }

    public int? NumeroDePoliza { get; set; }

    public int? IdMotivo { get; set; }

    public int? IdProgramaMuestra { get; set; }

    public int? Version { get; set; }

    public DateTime? PresentacionFecha { get; set; }

    public DateTime? ConsolidacionFecha { get; set; }

    public string? Observaciones { get; set; }

    public string? ConstanciaGUID { get; set; }

    public byte[]? ConstanciaArchivo { get; set; }

    public DateTime? FechaInsert { get; set; }
}
