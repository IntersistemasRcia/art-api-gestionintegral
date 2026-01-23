using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Commands.Create;

public class SRTComercializadorGOrganizadorCreateCommand : IRequest<SRTComercializadorGOrganizadorVm>
{
    public string? Descripcion { get; set; }

    public long CUIL { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public int ReferenteDatosInterno { get; set; }
}
