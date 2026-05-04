using core.Vms;
using MediatR;

namespace core.Features.Presentaciones.Queries.GetLatest;

public class PresentacionGetLatestQuery : IRequest<PresentacionVm?>
{
    public double EmpleadorCuit { get; set; }

    public PresentacionGetLatestQuery(double empleadorCuit)
    {
        EmpleadorCuit = empleadorCuit;
    }
}
