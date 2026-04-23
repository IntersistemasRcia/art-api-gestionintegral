using core.Vms;
using MediatR;

namespace core.Features.ObrasSociales.Queries.GetAll;

public class ObrasSocialesGetAllQuery : IRequest<IReadOnlyCollection<ObraSocialVm>>
{
}
