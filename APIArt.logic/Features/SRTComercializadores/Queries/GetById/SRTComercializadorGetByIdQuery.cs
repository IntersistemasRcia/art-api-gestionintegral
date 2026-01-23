using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTComercializadores.Queries.GetById;

public class SRTComercializadorGetByIdQuery : IRequest<SRTComercializadorVm>
{
    public int Id { get; set; }

    public SRTComercializadorGetByIdQuery(int id)
    {
        Id = id;
    }
}
