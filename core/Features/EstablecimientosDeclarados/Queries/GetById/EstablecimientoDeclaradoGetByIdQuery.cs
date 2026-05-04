using core.Vms;
using MediatR;

namespace core.Features.EstablecimientosDeclarados.Queries.GetById;

public class EstablecimientoDeclaradoGetByIdQuery : IRequest<EstablecimientoDeclaradoVm?>
{
    public int Id { get; set; }

    public EstablecimientoDeclaradoGetByIdQuery(int id)
    {
        Id = id;
    }
}
