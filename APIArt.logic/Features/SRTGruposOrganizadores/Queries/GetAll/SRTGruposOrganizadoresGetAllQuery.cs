using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Queries.GetAll;

public class SRTGruposOrganizadoresGetAllQuery : IRequest<List<SRTGrupoOrganizadorVm>>
{
}
