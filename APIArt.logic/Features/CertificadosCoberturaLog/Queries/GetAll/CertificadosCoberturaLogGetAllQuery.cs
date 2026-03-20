using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.CertificadosCoberturaLog.Queries.GetAll;

public class CertificadosCoberturaLogGetAllQuery : IRequest<IReadOnlyCollection<CertificadoCoberturaLogVm>>
{
    public long? Cuit { get; set; }
}
