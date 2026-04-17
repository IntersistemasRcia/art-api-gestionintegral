using core.Models;
using core.Specification;
using core.Features.Localidades.Queries.GetByCodPostal;
using core.Features.Localidades.Queries.GetByCodigo;
using core.Features.Localidades.Queries.GetByNombre;
using Microsoft.EntityFrameworkCore;

namespace core.Features.Localidades.Specs;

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
