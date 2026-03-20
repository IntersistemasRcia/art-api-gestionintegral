using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.CertificadosCoberturaLog.Queries.GetById;

public class CertificadosCoberturaLogGetByIdQuery : IRequest<CertificadoCoberturaLogVm?>
{
    public int Id { get; set; }

    public CertificadosCoberturaLogGetByIdQuery(int id)
    {
        Id = id;
    }
}
