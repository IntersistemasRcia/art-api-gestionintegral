using APIArt.core.Models;
using APIArt.core.Specification;
using ArtApiGestionIntegral.logic.Features.SRTPolizas.Queries.GetAll;

namespace ArtApiGestionIntegral.logic.Features.SRTPolizas.Specs;

public class SRTPolizasSpec : BaseSpecification<VPoliza>
{
    public SRTPolizasSpec(SRTPolizasGetAllQuery query) : base(x => (!query.CUIT.HasValue || x.Cuit == query.CUIT) &&
        (!query.ComercializadorInterno.HasValue || x.SrtcomercializadorInterno == query.ComercializadorInterno))
    {
        //AddInclude(x => x.Include(y => y.SRTComercializador)!.ThenInclude(y => y.SRTComercializadorOrganizador)!.ThenInclude(y => y.SRTComercializadorGOrganizador)!);
    }
}
