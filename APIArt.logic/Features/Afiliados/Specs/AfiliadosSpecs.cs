using APIArt.core.Models;
using APIArt.core.Specification;
using APIArt.logic.Features.Afiliados.Queries.GetByCUIL;

namespace APIArt.logic.Features.Afiliados.Specs;

public class AfiliadosSpecs : BaseSpecification<AfiliadoDato>
{
    public AfiliadosSpecs(AfiliadosGetByCUILQuery query)
    {
        Criteria = x => x.CUIL == query.CUIL;
    }
}
