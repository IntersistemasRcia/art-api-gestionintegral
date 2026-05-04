using core.Vms;
using MediatR;

namespace core.Features.AvisosObra.Queries.GetById;

public class AvisoObraGetByIdQuery : IRequest<AvisoObraVm?>
{
    public int Id { get; set; }

    public AvisoObraGetByIdQuery(int id)
    {
        Id = id;
    }
}
