using core.Vms;
using MediatR;

namespace core.Features.Trabajadores.Queries.GetById;

public class TrabajadorGetByIdQuery : IRequest<TrabajadorVm?>
{
    public int Id { get; set; }

    public TrabajadorGetByIdQuery(int id)
    {
        Id = id;
    }
}
