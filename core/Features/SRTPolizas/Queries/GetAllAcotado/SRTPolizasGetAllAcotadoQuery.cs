using ArtApiGestionIntegral.core.Vms;
using MediatR;


namespace core.Features.SRTPolizas.Queries.GetAllAcotado;

public class SRTPolizasGetAllAcotadoQuery : IRequest<IReadOnlyList<SRTPolizaAcotadoVm>>
{
    public long? CUIT { get; set; }

    public string? ComercializadoresInternos { get; set; }    
}
