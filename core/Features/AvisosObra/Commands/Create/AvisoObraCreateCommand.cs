using core.Vms;
using MediatR;

namespace core.Features.AvisosObra.Commands.Create;

public class AvisoObraCreateCommand : AvisoObraVm, IRequest<AvisoObraVm>
{
}
