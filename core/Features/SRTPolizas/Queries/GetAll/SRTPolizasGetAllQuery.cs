using ArtApiGestionIntegral.core.Vms;
using MediatR;


namespace core.Features.SRTPolizas.Queries.GetAll;

public class SRTPolizasGetAllQuery : IRequest<IReadOnlyList<SRTPolizaVm>>
{
    public long? CUIT { get; set; }

    public string? ComercializadoresInternos { get; set; }    
}
