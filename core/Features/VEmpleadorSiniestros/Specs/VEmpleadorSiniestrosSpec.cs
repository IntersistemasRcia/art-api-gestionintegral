using core.Models;
using core.Specification;

namespace core.Features.VEmpleadorSiniestros.Specs;

public class VEmpleadorSiniestrosSpec : BaseSpecification<VSiniestrosEmpleador>
{
    public VEmpleadorSiniestrosSpec(long cuit) : base()
    {
        if (cuit > 0)
        {
            Criteria = x => x.EmpCuit == cuit;
        }
    }
}
