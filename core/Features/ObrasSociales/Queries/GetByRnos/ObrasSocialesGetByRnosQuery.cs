using core.Vms;
using MediatR;

namespace core.Features.ObrasSociales.Queries.GetByRnos;

public class ObrasSocialesGetByRnosQuery : IRequest<ObraSocialVm>
{
    public double Rnos { get; set; }
    public ObrasSocialesGetByRnosQuery(double rnos)
    {
        Rnos = rnos;
    }
}
