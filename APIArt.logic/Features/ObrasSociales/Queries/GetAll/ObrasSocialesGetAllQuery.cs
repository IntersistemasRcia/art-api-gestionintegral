using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.ObrasSociales.Queries.GetAll;

public class ObrasSocialesGetAllQuery : IRequest<IReadOnlyCollection<ObraSocialVm>>
{
}
