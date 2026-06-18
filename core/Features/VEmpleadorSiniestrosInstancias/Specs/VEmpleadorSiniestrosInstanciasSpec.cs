using core.Models;
using core.Specification;

namespace core.Features.VEmpleadorSiniestrosInstancias.Specs;

public class VEmpleadorSiniestrosInstanciasSpec : BaseSpecification<VSiniestrosEmpleadorInstancia>
{
    public VEmpleadorSiniestrosInstanciasSpec(double denunciaNro)
        : base(x => x.DenunciaNro == denunciaNro)
    {
    }
}
