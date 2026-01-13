using APIArt.core.Specification;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.logic.Features.SRTPolizas.Queries.GetAll;
using Microsoft.EntityFrameworkCore;

namespace ArtApiGestionIntegral.logic.Features.SRTPolizas.Specs;

public class SRTPolizasSpec : BaseSpecification<SRTPoliza>
{
    public SRTPolizasSpec(SRTPolizasGetAllQuery query) : base(x => (!query.CUIT.HasValue || x.Cuit == query.CUIT) &&
        (!query.ComercializadorInterno.HasValue || x.SRTComercializadorInterno == query.ComercializadorInterno) &&
        (!query.OrganizadorComercializadorInterno.HasValue || x.SRTComercializador.SRTComercializadorOrganizador.Interno == query.OrganizadorComercializadorInterno) &&
        (!query.GrupoOrganizadorInterno.HasValue || x.SRTComercializador.SRTComercializadorOrganizador.SRTComercializadorGOrganizador.Interno == query.GrupoOrganizadorInterno))
    {
        AddInclude(x => x.Include(y => y.SRTComercializador)!.ThenInclude(y => y.SRTComercializadorOrganizador)!.ThenInclude(y => y.SRTComercializadorGOrganizador)!);
    }
}
