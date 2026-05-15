using core.Models.Common;

namespace core.Models.SVCC;

public class SVCCDenuncia : AuditableModel
{
    public decimal? Cuit { get; set; }

    public int? CodigoEstablecimientoEmpresa { get; set; }

    public decimal? CodigoDenuncia { get; set; }

    public decimal? CodigoVisita { get; set; }

    public DateTime? FechaDenuncia { get; set; }

    public int? Estado { get; set; }

    public DateTime? EstadoFecha { get; set; }

    public int? MotivoBaja { get; set; }

    public int? TipoOrganismo { get; set; }

    public int? Organismo { get; set; }

    public DateTime? NotificacionBaja { get; set; }
}
