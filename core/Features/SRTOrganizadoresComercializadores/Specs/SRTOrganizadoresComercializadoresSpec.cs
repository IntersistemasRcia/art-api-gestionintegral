using core.Specification;
using core.Models.SRT;
using core.Features.SRTOrganizadoresComercializadores.Queries.GetAll;
using Microsoft.EntityFrameworkCore;

namespace core.Features.SRTOrganizadoresComercializadores.Specs;

public class SRTOrganizadoresComercializadoresSpec : BaseSpecification<SRTComercializadorOrganizador>
{
    public SRTOrganizadoresComercializadoresSpec(SRTComercializadoresOrganizadoresGetAllQuery query) : base(x =>
        (!query.SRTComercializadorGOrganizadorInterno.HasValue || x.SRTComercializadorGOrganizadorInterno == query.SRTComercializadorGOrganizadorInterno) &&
        (!query.CUIL.HasValue || x.CUIL == query.CUIL)
    )
    {
        AddInclude(x => x.Include(y => y.SRTComercializadorGOrganizador)!);
    }
}
