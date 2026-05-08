using core.Contracts;
using core.Models;
using core.Specification;
using core.Features.EmpleadorPagosComercializador.Queries.GetAll;
using System.Linq.Expressions;

namespace core.Features.EmpleadorPagosComercializador.Specs;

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

        //Order by
        if (!string.IsNullOrWhiteSpace(query.OrderBy))
        {
            var orderSet = new HashSet<ISpecification<VEmpleadorPagosComercializador>.OrderDetails>();
            var fields = query.OrderBy.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var field in fields)
            {
                var trimmed = field.Trim();
                bool descending = trimmed.StartsWith("-");
                var property = descending ? trimmed.Substring(1) : trimmed;

                // Mapear el nombre del campo a la expresión correspondiente
                Expression<Func<VEmpleadorPagosComercializador, object>>? expr = property switch
                {
                    nameof(VEmpleadorPagosComercializador.Interno) => x => x.Interno,
                    nameof(VEmpleadorPagosComercializador.Periodo) => x => x.Periodo,
                    nameof(VEmpleadorPagosComercializador.Cuit) => x => x.Cuit,
                    _ => null
                };

                if (expr != null)
                {
                    orderSet.Add(new ISpecification<VEmpleadorPagosComercializador>.OrderDetails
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
        Pagination = new ISpecification<VEmpleadorPagosComercializador>.PaginationDetails
        {
            Skip = (query.PageIndex - 1) * query.PageSize,
            Take = query.PageSize
        };
    }
}