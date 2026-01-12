using APIArt.core.Specification;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.logic.Features.SRTComercializadores.Queries.GetAll;
using Microsoft.EntityFrameworkCore;

namespace ArtApiGestionIntegral.logic.Features.SRTComercializadores.Specs;

public class SRTComercializadoresSpec : BaseSpecification<SRTComercializador>
{
    public SRTComercializadoresSpec(SRTComercializadoresGetAllQuery query) : base(x =>
        (!query.CUIL.HasValue || x.Cuil == query.CUIL) &&
        (!query.SRTOrganizadorComercializadorInterno.HasValue || x.SRTOrganizadorComercializadorInterno == query.SRTOrganizadorComercializadorInterno) &&
        (!query.SRTGrupoOrganizadorInterno.HasValue || x.SRTOrganizadorComercializador!.SRTGrupoOrganizadorInterno == query.SRTGrupoOrganizadorInterno)
    )
    {
        AddInclude(x => x.Include(y => y.SRTOrganizadorComercializador)!.ThenInclude(y => y!.SRTGrupoOrganizador)!);
    }
}
