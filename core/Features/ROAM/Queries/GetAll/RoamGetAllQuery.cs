using core.Vms;
using MediatR;

namespace core.Features.ROAM.Queries.GetAll;

public class RoamGetAllQuery : IRequest<IReadOnlyCollection<RoamVm>>
{
}
