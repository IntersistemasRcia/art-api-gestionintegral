using APIArt.core.Specification;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Queries.GetAll;
using Microsoft.EntityFrameworkCore;

namespace ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Specs;

public class SRTOrganizadoresComercializadoresSpec : BaseSpecification<SRTOrganizadorComercializador>
{
    public SRTOrganizadoresComercializadoresSpec(SRTOrganizadoresComercializadoresGetAllQuery query) : base(x =>
        (!query.SRTGrupoOrganizadorInterno.HasValue || x.SRTGrupoOrganizadorInterno == query.SRTGrupoOrganizadorInterno)
    )
    {
        AddInclude(x => x.Include(y => y.SRTGrupoOrganizador)!);
    }
}
