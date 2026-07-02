using core.Models;
using core.Specification;
using core.Features.Afiliados.Queries.GetByCUIL;

namespace core.Features.Afiliados.Specs;

public class AfiliadosSpecs : BaseSpecification<AfiliadoDato>
{
    public AfiliadosSpecs(AfiliadosGetByCUILQuery query)
    {
        Criteria = x => x.CUIL == query.CUIL;
    }
}
