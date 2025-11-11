using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Denuncias.Queries.GetById;

public class DenunciasGetByIdQuery : IRequest<DenunciaVm>
{
    public int Interno { get; set; }
    public DenunciasGetByIdQuery(int interno)
    {
        Interno = interno;
    }
}
