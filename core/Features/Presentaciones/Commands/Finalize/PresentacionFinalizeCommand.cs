using core.Vms;
using MediatR;

namespace core.Features.Presentaciones.Commands.Finalize;

public class PresentacionFinalizeCommand : IRequest<PresentacionVm>
{
    public int Id { get; set; }

    public string? Observaciones { get; set; }
}
