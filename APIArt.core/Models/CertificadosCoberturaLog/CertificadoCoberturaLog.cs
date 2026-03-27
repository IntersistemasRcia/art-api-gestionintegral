using APIArt.core.Models.Common;

namespace APIArt.core.Models.CertificadosCoberturaLog;

public class CertificadoCoberturaLog : AuditableModel
{
    public long CuitEmpleador { get; set; }

    public long Poliza { get; set; }

    public string? RazonSocial { get; set; }

    public string? Destinatario { get; set; }

    public string? TipoCertificado { get; set; }

    public DateTime FechaHora { get; set; }
}
