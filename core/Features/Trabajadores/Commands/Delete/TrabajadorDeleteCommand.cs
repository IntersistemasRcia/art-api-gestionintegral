using core.Vms;
using MediatR;

namespace core.Features.Trabajadores.Commands.Delete;

public class TrabajadorDeleteCommand : IRequest<TrabajadorVm>
{
    public int Id { get; set; }

    public TrabajadorDeleteCommand(int id)
    {
        Id = id;
    }
}
