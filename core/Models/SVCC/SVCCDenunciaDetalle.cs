using core.Models.Common;

namespace core.Models.SVCC;

public class SVCCDenunciaDetalle : AuditableModel
{
    public int? SvccDenunciaInterno { get; set; }

    public int? CodigoDetalle { get; set; }

    public DateTime? FechaNotificacion { get; set; }

    public DateTime? FechaRegularizacion { get; set; }

    public DateTime? FechaPlazoRegularizacion { get; set; }

    public int? CodigoResultado { get; set; }

    public int? CodigoMotivo { get; set; }

    public string? Observacion { get; set; }

    public DateTime? NotificacionRegularizacion { get; set; }
}
