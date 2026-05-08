using core.Vms;
using MediatR;

namespace core.Features.Presentaciones.Commands.GetConstancia;

public class PresentacionGetConstanciaCommand : IRequest<byte[]?>
{
    public int Id { get; set; }

    public PresentacionGetConstanciaCommand(int id)
    {
        Id = id;
    }
}
