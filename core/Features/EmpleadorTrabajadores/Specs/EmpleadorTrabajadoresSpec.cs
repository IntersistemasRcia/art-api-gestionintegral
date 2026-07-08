using core.Contracts;
using core.Models;
using core.Specification;
using core.Features.EmpleadorTrabajadores.Queries.GetByCUIT;

namespace core.Features.EmpleadorTrabajadores.Specs;

public class EmpleadorTrabajadoresSpec : BaseSpecification<EmpleadorTrabajador>
{
    public EmpleadorTrabajadoresSpec(EmpleadorTrabajadoresGetByCUITQuery query) : base(x => x.CUIT == query.CUIL && query.Periodos.Contains(x.Periodo))
    {
        Pagination = new ISpecification<EmpleadorTrabajador>.PaginationDetails
        {
            Skip = (query.PageIndex - 1) * query.PageSize,
            Take = query.PageSize
        };
    }
}
