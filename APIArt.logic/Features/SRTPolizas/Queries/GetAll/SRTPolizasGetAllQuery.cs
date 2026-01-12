using ArtApiGestionIntegral.core.Vms;
using MediatR;


namespace ArtApiGestionIntegral.logic.Features.SRTPolizas.Queries.GetAll;

public class SRTPolizasGetAllQuery : IRequest<IReadOnlyList<SRTPolizaVm>>
{
    public long? CUIT { get; set; }

    //public int? ComercializadorInterno { get; set; }

    //public int? OrganizadorComercializadorInterno { get; set; }

    //public int? GrupoOrganizadorInterno { get; set; }
}
