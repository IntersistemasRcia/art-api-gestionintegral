using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Commands.Create;

public class SRTComercializadorOrganizadorCreateCommand : IRequest<SRTComercializadorOrganizadorVm>
{
    public int SRTComercializadorGOrganizadorInterno { get; set; }

    public string? Observaciones { get; set; }

    public long CUIL { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public int ReferenteDatosInterno { get; set; }
}
