using core.Vms;
using MediatR;

namespace core.Features.AvisosObra.Commands.Update;

public class AvisoObraUpdateCommand : AvisoObraVm, IRequest<AvisoObraVm>
{
}
