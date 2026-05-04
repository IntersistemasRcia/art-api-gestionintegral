using core.Vms;
using MediatR;

namespace core.Features.Sustancias.Commands.Delete;

public class SustanciaDeleteCommand : IRequest<SustanciaVm>
{
    public int Id { get; set; }

    public SustanciaDeleteCommand(int id)
    {
        Id = id;
    }
}
