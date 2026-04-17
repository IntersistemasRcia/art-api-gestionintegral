using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace core.Features.SRTComercializadores.Queries.GetById;

public class SRTComercializadorGetByIdQuery : IRequest<SRTComercializadorVm>
{
    public int Id { get; set; }

    public SRTComercializadorGetByIdQuery(int id)
    {
        Id = id;
    }
}
