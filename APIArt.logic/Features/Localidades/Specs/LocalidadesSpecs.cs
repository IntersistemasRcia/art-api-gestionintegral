using APIArt.core.Models;
using APIArt.core.Specification;
using APIArt.logic.Features.Localidades.Queries.GetByCodPostal;
using ArtApiGestionIntegral.logic.Features.Localidades.Queries.GetByCodigo;
using ArtApiGestionIntegral.logic.Features.Localidades.Queries.GetByNombre;
using Microsoft.EntityFrameworkCore;

namespace APIArt.logic.Features.Localidades.Specs;

public class LocalidadesSpecs : BaseSpecification<RefLocalidad>
{
    public LocalidadesSpecs(LocalidadesGetByCodPostalQuery query) : base(x => x.CodPostal == query.CodPostal)
    {
        AddInclude(x => x.Include(t => t.SRTProvincia));
    }

    public LocalidadesSpecs(LocalidadesGetByNombreQuery query) : base(x => x.Nombre.Contains(query.Nombre))
    {
        AddInclude(x => x.Include(t => t.SRTProvincia));
    }

    public LocalidadesSpecs(LocalidadesGetByCodigoQuery query) : base(x => x.Codigo == query.Codigo)
    {
        AddInclude(x => x.Include(t => t.SRTProvincia));
    }
}
