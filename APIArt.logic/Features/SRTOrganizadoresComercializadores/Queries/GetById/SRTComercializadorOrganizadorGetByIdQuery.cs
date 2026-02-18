using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Queries.GetById;

public class SRTComercializadorOrganizadorGetByIdQuery : IRequest<SRTComercializadorOrganizadorVm>
{    
    public int Id { get; set; }

    public SRTComercializadorOrganizadorGetByIdQuery(int id)
    {
        Id = id;
    }
}