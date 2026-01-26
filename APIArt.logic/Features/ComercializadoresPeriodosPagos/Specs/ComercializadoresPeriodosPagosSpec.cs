using APIArt.core.Models;
using APIArt.core.Specification;
using ArtApiGestionIntegral.logic.Features.ComercializadoresPeriodosPagos.Queries.GetAll;

namespace ArtApiGestionIntegral.logic.Features.ComercializadoresPeriodosPagos.Specs;

public class ComercializadoresPeriodosPagosSpec : BaseSpecification<VComercializadorPeriodosPago>
{
    List<int> comercializadoresInternos = new List<int>();
    
    public ComercializadoresPeriodosPagosSpec(ComercializadoresPeriodosPagosGetAllQuery query) 
    {
        query.ComercializadoresInternos?.Split(',').ToList().ForEach(x =>
        {
            if (int.TryParse(x, out int val))
            {
                comercializadoresInternos.Add(val);
            }
        });

        if (comercializadoresInternos.Count > 0)
        {
            Criteria = x => comercializadoresInternos.Count == 0 || comercializadoresInternos.Contains(x.SrtcomercializadorInterno);
        }        
    }
}
