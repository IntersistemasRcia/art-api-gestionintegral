using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace core.Features.SRTComercializadores.Commands.Delete;

public class SRTComercializadorDeleteCommand : IRequest<bool>
{
    public SRTComercializadorDeleteCommand(int id)
    {
        Id = id;
    }

    public int Id { get; set; }
}
