using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Afiliados.Queries.GetByCUIL;

public class AfiliadosGetByCUILQuery : IRequest<AfiliadoVm>
{   
    public double CUIL { get; set; }
}
