using ArtApiGestionIntegral.core.Vms;
using MediatR;


namespace ArtApiGestionIntegral.logic.Features.SRTComercializadores.Queries.GetAll;

public class SRTComercializadoresGetAllQuery : IRequest<IReadOnlyList<SRTComercializadorVm>>
{
    public long? CUIL { get; set; }
    public int? SRTOrganizadorComercializadorInterno { get; set; }

    public int? SRTGrupoOrganizadorInterno { get; set; }
}
