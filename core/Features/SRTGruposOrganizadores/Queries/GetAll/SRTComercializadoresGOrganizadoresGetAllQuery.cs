using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace core.Features.SRTGruposOrganizadores.Queries.GetAll;

public class SRTComercializadoresGOrganizadoresGetAllQuery : IRequest<List<SRTComercializadorGOrganizadorVm>>
{
    public long? CUIL { get; set; }
}
