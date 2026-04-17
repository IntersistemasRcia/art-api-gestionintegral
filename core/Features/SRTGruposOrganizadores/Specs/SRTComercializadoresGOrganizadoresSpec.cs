using core.Specification;
using core.Models.SRT;
using core.Features.SRTGruposOrganizadores.Queries.GetAll;

namespace core.Features.SRTGruposOrganizadores.Specs;

public class SRTComercializadoresGOrganizadoresSpec : BaseSpecification<SRTComercializadorGOrganizador>
{
    public SRTComercializadoresGOrganizadoresSpec(SRTComercializadoresGOrganizadoresGetAllQuery query) : base(x =>
        (!query.CUIL.HasValue || x.CUIL == query.CUIL)
    )
    {
        
    }
}
