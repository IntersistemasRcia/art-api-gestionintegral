using core.Vms;
using MediatR;

namespace core.Features.ObrasSociales.Queries.GetById;

public class ObrasSocialesGetByIdQuery : IRequest<ObraSocialVm>
{
    public int Id { get; set; }
    public ObrasSocialesGetByIdQuery(int id)
    {
        Id = id;
    }
}
