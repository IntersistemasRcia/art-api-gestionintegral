using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.FormulariosRGRL.Queries.GetById;

public class FormulariosRGRLGetByIdQuery : IRequest<FormularioRGRLVm>
{
    public FormulariosRGRLGetByIdQuery(int interno)
    {
        Interno = interno;
    }
    public int Interno { get; set; }
}
