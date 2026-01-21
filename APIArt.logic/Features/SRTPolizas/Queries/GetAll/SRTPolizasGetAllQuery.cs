using ArtApiGestionIntegral.core.Vms;
using MediatR;


namespace ArtApiGestionIntegral.logic.Features.SRTPolizas.Queries.GetAll;

public class SRTPolizasGetAllQuery : IRequest<IReadOnlyList<SRTPolizaVm>>
{
    public long? CUIT { get; set; }

    public string? ComercializadoresInternos { get; set; }    
}
