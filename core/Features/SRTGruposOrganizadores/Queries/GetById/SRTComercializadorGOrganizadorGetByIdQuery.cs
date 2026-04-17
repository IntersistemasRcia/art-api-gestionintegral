using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace core.Features.SRTGruposOrganizadores.Queries.GetById;

public class SRTComercializadorGOrganizadorGetByIdQuery : IRequest<SRTComercializadorGOrganizadorVm>
{
    public int Id { get; set; }

    public SRTComercializadorGOrganizadorGetByIdQuery(int id)
    {
        Id = id;
    }
}
