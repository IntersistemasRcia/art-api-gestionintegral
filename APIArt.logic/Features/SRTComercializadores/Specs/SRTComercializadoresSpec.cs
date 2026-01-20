using APIArt.core.Models;
using APIArt.core.Specification;
using ArtApiGestionIntegral.logic.Features.SRTComercializadores.Queries.GetAll;

namespace ArtApiGestionIntegral.logic.Features.SRTComercializadores.Specs;

public class SRTComercializadoresSpec : BaseSpecification<VComercializador>
{
    private List<int> comercializadoresOrganizadoresInternos = [];
    public SRTComercializadoresSpec(SRTComercializadoresGetAllQuery query) : base()
    {
        //AddInclude(x => x.Include(y => y.SRTComercializadorOrganizador)!.ThenInclude(y => y!.SRTComercializadorGOrganizador)!);
        if (!string.IsNullOrEmpty(query.ComercializadoresOrganizadoresInternos))
        {
            query.ComercializadoresOrganizadoresInternos?.Split(',').ToList().ForEach(x =>
            {
                if (int.TryParse(x, out int val))
                {
                    comercializadoresOrganizadoresInternos.Add(val);
                }
            });
        }

        Criteria = x =>
        (!query.CUIL.HasValue || x.Cuil == query.CUIL) &&
        (string.IsNullOrEmpty(query.ComercializadoresOrganizadoresInternos) || comercializadoresOrganizadoresInternos.Contains(x.ComercializadorOrganizadorInterno));
    }
}
