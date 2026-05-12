using core.Contracts;
using core.Features.VEmpleadorDDJJ.Queries.GetAll;
using core.Models;
using core.Specification;
using System.Linq.Expressions;

namespace core.Features.VEmpleadorDDJJ.Specs;

public class VEmpleadorDDJJSpec : BaseSpecification<VEmpleadorDdjj>
{
    public VEmpleadorDDJJSpec(VEmpleadorDDJJGetAllQuery query) : base(x =>
        (query.RolName == "Administrador" && (query.CUIT == null || !query.CUIT.Any())) || query.CUIT.Contains((long)x.Cuit))     
    {
        // Ordenamiento múltiple
        if (!string.IsNullOrWhiteSpace(query.OrderBy))
        {
            var orderSet = new HashSet<ISpecification<VEmpleadorDdjj>.OrderDetails>();
            var fields = query.OrderBy.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var field in fields)
            {
                var trimmed = field.Trim();
                bool descending = trimmed.StartsWith("-");
                var property = descending ? trimmed.Substring(1) : trimmed;

                // Mapear el nombre del campo a la expresión correspondiente
                Expression<Func<VEmpleadorDdjj, object>> expr = property switch
                {
                    nameof(VEmpleadorDdjj.Periodo) => x => x.Periodo,
                    _ => x => x.Interno // Ordenamiento por defecto si el campo no coincide
                };

                if (expr != null)
                {
                    orderSet.Add(new ISpecification<VEmpleadorDdjj>.OrderDetails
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
        Pagination = new ISpecification<VEmpleadorDdjj>.PaginationDetails
        {
            Skip = (query.PageIndex - 1) * query.PageSize,
            Take = query.PageSize
        };
    }    
}
