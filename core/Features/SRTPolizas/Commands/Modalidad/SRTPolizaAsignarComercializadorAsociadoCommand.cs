using ArtApiGestionIntegral.core.Vms;
using MediatR;
using System.Text.Json.Serialization;

namespace core.Features.SRTPolizas.Commands.Modalidad;

public class SRTPolizaAsignarComercializadorAsociadoCommand : IRequest<SRTPolizaVm>
{
    [JsonIgnore]
    public int Interno { get; set; }
    public int SRTComercializadorAsociadoInterno { get; set; }
}
