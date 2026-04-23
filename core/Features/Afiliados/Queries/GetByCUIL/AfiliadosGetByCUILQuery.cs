using core.Vms;
using MediatR;

namespace core.Features.Afiliados.Queries.GetByCUIL;

public class AfiliadosGetByCUILQuery : IRequest<AfiliadoVm>
{   
    public double CUIL { get; set; }
}
