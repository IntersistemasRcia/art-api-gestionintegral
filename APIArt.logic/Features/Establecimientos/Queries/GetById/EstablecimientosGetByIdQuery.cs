using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Establecimientos.Queries.GetById;

public class EstablecimientosGetByIdQuery : IRequest<EstablecimientoVm>
{
    public int Id { get; set; }
}
