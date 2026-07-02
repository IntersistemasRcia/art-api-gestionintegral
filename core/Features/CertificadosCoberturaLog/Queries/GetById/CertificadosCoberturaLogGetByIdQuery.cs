using core.Vms;
using MediatR;

namespace core.Features.CertificadosCoberturaLog.Queries.GetById;

public class CertificadosCoberturaLogGetByIdQuery : IRequest<CertificadoCoberturaLogVm?>
{
    public int Id { get; set; }

    public CertificadosCoberturaLogGetByIdQuery(int id)
    {
        Id = id;
    }
}
