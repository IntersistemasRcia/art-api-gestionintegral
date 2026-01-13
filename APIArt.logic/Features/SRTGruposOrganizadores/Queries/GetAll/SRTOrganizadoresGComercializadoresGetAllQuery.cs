using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Queries.GetAll;

public class SRTOrganizadoresGComercializadoresGetAllQuery : IRequest<List<SRTComercializadorGOrganizadorVm>>
{
    public long? CUIL { get; set; }
}
