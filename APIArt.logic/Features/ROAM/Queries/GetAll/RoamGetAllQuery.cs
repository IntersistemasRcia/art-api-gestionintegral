using APIArt.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.ROAM.Queries.GetAll;

public class RoamGetAllQuery : IRequest<IReadOnlyCollection<RoamVm>>
{
}
