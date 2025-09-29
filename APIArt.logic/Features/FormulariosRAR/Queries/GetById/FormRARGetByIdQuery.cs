using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.FormulariosRAR.Queries.GetById;

public class FormRARGetByIdQuery : IRequest<FormularioRARVm>
{
    public FormRARGetByIdQuery(int interno)
    {
        Interno = interno;
    }
    public int Interno { get; set; }
}
