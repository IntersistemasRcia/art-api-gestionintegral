using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Queries.GetAll;

public class SRTOrganizadoresComercializadoresGetAllQuery : IRequest<List<SRTOrganizadorComercializadorVm>>
{
    public int? SRTGrupoOrganizadorInterno { get; set; }
}
