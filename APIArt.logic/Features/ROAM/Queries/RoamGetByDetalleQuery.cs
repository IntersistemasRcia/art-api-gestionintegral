using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.ROAM.Queries;

public class RoamGetByDetalleQuery : IRequest<IReadOnlyCollection<RoamVm>>
{
    public string? Detalle { get; set; }
}
