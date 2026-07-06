using core.Contracts;
using core.Models;
using core.Specification;
using Microsoft.EntityFrameworkCore;

namespace core.Features.AfiliadosCuentaCorriente.Specs;

public class AfiliadoCuentaCorrienteSpecs : BaseSpecification<AfiliadoCuentaCorriente>
{
    public AfiliadoCuentaCorrienteSpecs(AfiliadosCuentaCorrienteParameters parameters) : base(parameters)
    {
        var orderSet = new HashSet<ISpecification<AfiliadoCuentaCorriente>.OrderDetails>();

        orderSet.Add(new ISpecification<AfiliadoCuentaCorriente>.OrderDetails
        {
            By = x => x.Periodo,
            Descending = false
        });

        Order = orderSet;
        //AddInclude(p => p.Include(y => y.AfiliadoDatos));
    }

    public AfiliadoCuentaCorrienteSpecs(int pId) : base(x => x.Interno == pId)
    {
        //AddInclude(p => p.Include(y => y.AfiliadoDatos));
    }
}
