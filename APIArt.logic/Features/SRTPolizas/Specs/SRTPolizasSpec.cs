using APIArt.core.Models;
using APIArt.core.Specification;
using ArtApiGestionIntegral.logic.Features.SRTPolizas.Queries.GetAll;

namespace ArtApiGestionIntegral.logic.Features.SRTPolizas.Specs;

public class SRTPolizasSpec : BaseSpecification<VPoliza>
{
    List<int> comercializadoresInternos = new List<int>();
    
    public SRTPolizasSpec(SRTPolizasGetAllQuery query) 
    {
        //AddInclude(x => x.Include(y => y.SRTComercializador)!.ThenInclude(y => y.SRTComercializadorOrganizador)!.ThenInclude(y => y.SRTComercializadorGOrganizador)!);
        query.ComercializadoresInternos?.Split(',').ToList().ForEach(x =>
        {
            if (int.TryParse(x, out int val))
            {
                comercializadoresInternos.Add(val);
            }
        });

        Criteria = x => (!query.CUIT.HasValue || x.Cuit == query.CUIT) &&
                        (comercializadoresInternos.Count == 0 || comercializadoresInternos.Contains(x.SrtcomercializadorInterno.Value));
    }
}
