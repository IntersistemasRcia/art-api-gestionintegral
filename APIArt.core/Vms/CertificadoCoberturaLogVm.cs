namespace APIArt.core.Vms;

public class CertificadoCoberturaLogVm
{
    public int Interno { get; set; }

    public long CuitEmpleador { get; set; }

    public long Poliza { get; set; }

    public string? RazonSocial { get; set; }

    public string? Destinatario { get; set; }

    public string? TipoCertificado { get; set; }

    public DateTime FechaHora { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }
}
