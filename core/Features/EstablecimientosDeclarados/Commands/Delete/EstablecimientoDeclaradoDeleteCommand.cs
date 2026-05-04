using core.Vms;
using MediatR;

namespace core.Features.EstablecimientosDeclarados.Commands.Delete;

public class EstablecimientoDeclaradoDeleteCommand : IRequest<EstablecimientoDeclaradoVm>
{
    public int Id { get; set; }

    public EstablecimientoDeclaradoDeleteCommand(int id)
    {
        Id = id;
    }
}
