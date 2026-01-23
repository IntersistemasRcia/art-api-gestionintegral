using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Commands.Delete;

public class SRTComercializadorOrganizadorDeleteCommand : IRequest<bool>
{
    public SRTComercializadorOrganizadorDeleteCommand(int id)
    {
        Id = id;
    }

    public int Id { get; set; }
}
