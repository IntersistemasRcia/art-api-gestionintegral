using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Commands.Delete;

public class SRTComercializadorGOrganizadorDeleteCommand : IRequest<bool>
{
    public SRTComercializadorGOrganizadorDeleteCommand(int id)
    {
        Id = id;
    }

    public int Id { get; set; }
}
