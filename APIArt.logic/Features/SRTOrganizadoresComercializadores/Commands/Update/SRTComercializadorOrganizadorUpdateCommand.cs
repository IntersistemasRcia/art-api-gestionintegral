using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Commands.Update;

public class SRTComercializadorOrganizadorUpdateCommand : IRequest<SRTComercializadorOrganizadorVm>
{
    public int Interno { get; set; }

    public int SRTComercializadorGOrganizadorInterno { get; set; }

    public string? Observaciones { get; set; }

    public long CUIL { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public int ReferenteDatosInterno { get; set; }
}
