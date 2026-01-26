using APIArt.core.Models;
using APIArt.core.Specification;
using ArtApiGestionIntegral.logic.Features.EmpleadorPagosComercializador.Queries.GetAll;

namespace ArtApiGestionIntegral.logic.Features.EmpleadorPagosComercializador.Specs;

public class EmpleadorPagosComercializadorSpec : BaseSpecification<VEmpleadorPagosComercializador>
{
    List<int> comercializadoresInternos = new List<int>();
    
    public EmpleadorPagosComercializadorSpec(EmpleadorPagosComercializadorGetAllQuery query) 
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
            Criteria = x => (comercializadoresInternos.Count == 0 || comercializadoresInternos.Contains(x.SrtcomercializadorInterno.Value)) && (!query.Periodo.HasValue || x.Periodo == query.Periodo.Value);
        }        
    }
}