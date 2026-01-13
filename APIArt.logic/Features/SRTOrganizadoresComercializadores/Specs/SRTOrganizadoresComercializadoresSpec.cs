using APIArt.core.Specification;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Queries.GetAll;
using Microsoft.EntityFrameworkCore;

namespace ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Specs;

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
