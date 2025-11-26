using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.ObrasSociales.Queries;

public class ObrasSocialesGetAllQuery : IRequest<IReadOnlyCollection<ObraSocialVm>>
{
}
