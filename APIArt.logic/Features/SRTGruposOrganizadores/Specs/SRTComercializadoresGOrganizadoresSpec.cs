using APIArt.core.Specification;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Queries.GetAll;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Specs;

public class SRTComercializadoresGOrganizadoresSpec : BaseSpecification<SRTComercializadorGOrganizador>
{
    public SRTComercializadoresGOrganizadoresSpec(SRTOrganizadoresGComercializadoresGetAllQuery query) : base(x =>
        (!query.CUIL.HasValue || x.CUIL == query.CUIL)
    )
    {
        
    }
}
