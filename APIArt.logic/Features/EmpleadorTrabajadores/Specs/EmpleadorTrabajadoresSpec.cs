using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.core.Specification;
using ArtApiGestionIntegral.logic.Features.EmpleadorTrabajadores.Queries.GetByCUIT;

namespace ArtApiGestionIntegral.logic.Features.EmpleadorTrabajadores.Specs;

public class EmpleadorTrabajadoresSpec : BaseSpecification<EmpleadorTrabajador>
{
    public EmpleadorTrabajadoresSpec(EmpleadorTrabajadoresGetByCUITQuery query) : base(x => x.CUIT == query.CUIL && x.Periodo == query.Perido)
    {
        Pagination = new ISpecification<EmpleadorTrabajador>.PaginationDetails
        {
            Skip = (query.PageIndex - 1) * query.PageSize,
            Take = query.PageSize
        };
    }
}
