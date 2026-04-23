using core.Vms;
using MediatR;

namespace core.Features.CertificadosCoberturaLog.Commands.Create;

public class CertificadoCoberturaLogCreateCommand : IRequest<CertificadoCoberturaLogVm>
{
    public long Cuit { get; set; }

    public long Poliza { get; set; }

    public string? RazonSocial { get; set; }

    public string? Destinatario { get; set; }

    public string? TipoCertificado { get; set; }
}
