using APIArt.core.Contracts;
using APIArt.core.Models.Denuncias;
using APIArt.core.Specification;
using APIArt.logic.Features.Denuncias.Queries.GetAll;
using Microsoft.EntityFrameworkCore;

namespace APIArt.logic.Features.Denuncias.Specs;

public class DenunciasSpec : BaseSpecification<Denuncia>
{
    public DenunciasSpec(DenunciasGetAllQuery query)
        : base(x => !query.Estado.HasValue || (int)x.Estado.Value == query.Estado)
    {
        AddInclude(x => x.Include(x => x.DenunciaCanalIngreso)!);

        Pagination = new ISpecification<Denuncia>.PaginationDetails
        {
            Skip = (query.PageIndex - 1) * query.PageSize,
            Take = query.PageSize
        };
    }
}
