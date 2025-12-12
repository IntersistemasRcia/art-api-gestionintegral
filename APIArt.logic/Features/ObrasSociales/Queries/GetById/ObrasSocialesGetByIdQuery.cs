using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.ObrasSociales.Queries.GetById;

public class ObrasSocialesGetByIdQuery : IRequest<ObraSocialVm>
{
    public int Id { get; set; }
    public ObrasSocialesGetByIdQuery(int id)
    {
        Id = id;
    }
}
