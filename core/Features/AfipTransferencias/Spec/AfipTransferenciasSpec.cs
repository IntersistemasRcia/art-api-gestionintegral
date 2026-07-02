using core.Contracts;
using core.Models;
using core.Specification;
using core.Features.AfipTransferencias.Queries.GetAll;
using System.Linq.Expressions;
using core.Helpers;

namespace core.Features.AfipTransferencias.Specs;

public class AfipTransferenciasSpec : BaseSpecification<AfipTransferencia>
{
    public AfipTransferenciasSpec(AfipTransferenciasGetAllQuery query) : base(x =>
        (!query.Periodo.HasValue || x.Periodo == query.Periodo) &&
        (!query.CuitContribuyente.HasValue || x.CuitContribuyente == query.CuitContribuyente) &&
        (!query.FechaProceso.HasValue || x.FechProc >= DateTimeHelper.ConvertirFecha(query.PrimerDia.Value) && x.FechProc <= DateTimeHelper.ConvertirFecha(query.UltimoDia.Value))
    )
    {
        //Order by
        if (!string.IsNullOrWhiteSpace(query.OrderBy))
        {
            var orderSet = new HashSet<ISpecification<AfipTransferencia>.OrderDetails>();
            var fields = query.OrderBy.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var field in fields)
            {
                var trimmed = field.Trim();
                bool descending = trimmed.StartsWith("-");
                var property = descending ? trimmed.Substring(1) : trimmed;

                // Mapear el nombre del campo a la expresión correspondiente
                Expression<Func<AfipTransferencia, object>>? expr = property switch
                {
                    nameof(AfipTransferencia.Interno) => x => x.Interno,
                    nameof(AfipTransferencia.Periodo) => x => x.Periodo,
                    _ => null
                };

                if (expr != null)
                {
                    orderSet.Add(new ISpecification<AfipTransferencia>.OrderDetails
                    {
                        By = expr,
                        Descending = descending
                    });
                }
            }

            if (orderSet.Count > 0)
                Order = orderSet;
        }

        // Implementación de paginación
        Pagination = new ISpecification<AfipTransferencia>.PaginationDetails
        {
            Skip = (query.PageIndex - 1) * query.PageSize,
            Take = query.PageSize
        };
    }
}