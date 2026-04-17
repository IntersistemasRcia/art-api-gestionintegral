using core.Vms;
using MediatR;

namespace core.Features.FormulariosRGRL.Queries.GetById;

public class FormRGRLGetByIdQuery : IRequest<FormularioRGRLVm>
{
    public FormRGRLGetByIdQuery(int interno)
    {
        Interno = interno;
    }
    public int Interno { get; set; }
}
