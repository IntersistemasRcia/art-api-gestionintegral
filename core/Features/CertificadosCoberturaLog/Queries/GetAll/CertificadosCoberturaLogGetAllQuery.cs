using core.Vms;
using MediatR;

namespace core.Features.CertificadosCoberturaLog.Queries.GetAll;

public class CertificadosCoberturaLogGetAllQuery : IRequest<IReadOnlyCollection<CertificadoCoberturaLogVm>>
{
    public long? Cuit { get; set; }
}
