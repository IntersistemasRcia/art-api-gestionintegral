using core.Vms;
using MediatR;

namespace core.Features.Presentaciones.Queries.GetLatest;

public class PresentacionGetLatestQuery : IRequest<IReadOnlyList<PresentacionVm>>
{
    public List<double>? EmpleadorCuit { get; set; }

    public PresentacionGetLatestQuery(List<double>? empleadorCuit)
    {
        EmpleadorCuit = empleadorCuit;
    }
}
