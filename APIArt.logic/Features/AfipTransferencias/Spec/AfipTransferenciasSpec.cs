using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.core.Specification;
using ArtApiGestionIntegral.logic.Features.AfipTransferencias.Queries.GetAll;

namespace ArtApiGestionIntegral.logic.Features.AfipTransferencias.Specs;

public class AfipTransferenciasSpec : BaseSpecification<AfipTransferencia>
{
    public AfipTransferenciasSpec(AfipTransferenciasGetAllQuery query) : base(x =>
        (!query.Periodo.HasValue || x.Periodo == query.Periodo) &&
        (!query.CuitContribuyente.HasValue || x.CuitContribuyente == query.CuitContribuyente)
    )
    {
        // Implementación de paginación
        Pagination = new ISpecification<AfipTransferencia>.PaginationDetails
        {
            Skip = (query.PageIndex - 1) * query.PageSize,
            Take = query.PageSize
        };
    }
}