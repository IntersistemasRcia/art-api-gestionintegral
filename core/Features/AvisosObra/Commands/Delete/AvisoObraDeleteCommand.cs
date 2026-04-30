using core.Vms;
using MediatR;

namespace core.Features.AvisosObra.Commands.Delete;

public class AvisoObraDeleteCommand : IRequest<AvisoObraVm>
{
    public int Id { get; set; }

    public AvisoObraDeleteCommand(int id)
    {
        Id = id;
    }
}
