using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Queries.GetById;

public class SRTComercializadorGOrganizadorGetByIdQuery : IRequest<SRTComercializadorGOrganizadorVm>
{
    public int Id { get; set; }

    public SRTComercializadorGOrganizadorGetByIdQuery(int id)
    {
        Id = id;
    }
}
