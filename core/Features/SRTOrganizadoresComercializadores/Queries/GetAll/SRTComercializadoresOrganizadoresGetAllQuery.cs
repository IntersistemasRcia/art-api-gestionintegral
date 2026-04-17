using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace core.Features.SRTOrganizadoresComercializadores.Queries.GetAll;

public class SRTComercializadoresOrganizadoresGetAllQuery : IRequest<List<SRTComercializadorOrganizadorVm>>
{
    public int? SRTComercializadorGOrganizadorInterno { get; set; }

    public long? CUIL { get; set; }
}
