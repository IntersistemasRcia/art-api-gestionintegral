using core.Models.Common;

namespace core.Models.SRT;

public class SRTComercializadorAsociado : AuditableModel
{
    public int SRTComercializadorInterno { get; set; }

    public SRTComercializador? SRTComercializador { get; set; }

    public string? Tipo { get; set; }

    public int AsociadoId { get; set; }     

    public DateTime? FechaBaja { get; set; }
}
