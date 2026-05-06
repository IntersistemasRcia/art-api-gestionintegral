using core.Contracts;
using core.Features.Presentaciones.Queries.GetLatest;
using core.Models;
using core.Specification;

namespace core.Features.Presentaciones.Specs;

public class PresentacionesSpecs : BaseSpecification<SvccPresentacion>
{
    public PresentacionesSpecs(PresentacionGetLatestQuery query) : base(x => (query.Rol == "Administrador" && (query.EmpleadorCuit == null || !query.EmpleadorCuit.Any())) || query.EmpleadorCuit.Contains(x.EmpleadorCuit.Value))
    {
        // Implementación de paginación
        query.PageIndex = Math.Max(1, query.PageIndex);
        query.PageSize = Math.Max(1, query.PageSize);

        Pagination = new ISpecification<SvccPresentacion>.PaginationDetails
        {
            Skip = (query.PageIndex - 1) * query.PageSize,
            Take = query.PageSize
        };
    }
}
