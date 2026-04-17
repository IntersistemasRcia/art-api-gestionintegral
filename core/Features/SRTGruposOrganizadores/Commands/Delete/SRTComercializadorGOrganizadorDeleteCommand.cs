using MediatR;

namespace core.Features.SRTGruposOrganizadores.Commands.Delete;

public class SRTComercializadorGOrganizadorDeleteCommand : IRequest<bool>
{
    public SRTComercializadorGOrganizadorDeleteCommand(int id)
    {
        Id = id;
    }

    public int Id { get; set; }
}
