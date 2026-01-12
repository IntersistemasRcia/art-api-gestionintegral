using APIArt.core.Specification;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.logic.Features.SRTPolizas.Queries.GetAll;

namespace ArtApiGestionIntegral.logic.Features.SRTPolizas.Specs;

public class SRTPolizasSpec : BaseSpecification<SRTPoliza>
{
    public SRTPolizasSpec(SRTPolizasGetAllQuery query) : base(x => !query.CUIT.HasValue || x.Cuit == query.CUIT)
    {
        
    }
}
