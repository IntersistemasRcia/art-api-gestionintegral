using APIArt.core.Contracts;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Specification;
using APIArt.logic.Features.FormulariosRAR.Queries.GetByCUIT;
using APIArt.logic.Features.FormulariosRAR.Queries.GetById;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace APIArt.logic.Features.FormulariosRAR.Specs;

public class FormRARSpec : BaseSpecification<FormularioRAR>
{
    public FormRARSpec(FormRARGetBySpecsQuery query) : base(x =>
        (!query.CUIT.HasValue || x.RefEstablecimiento!.ReferenteDatos!.Cuit == query.CUIT)
        && (!query.FechaPresentacion.HasValue || x.FechaPresentacion == query.FechaPresentacion.Value)
        && (!query.RefEstablecimientoId.HasValue || x.InternoEstablecimiento == query.RefEstablecimientoId.Value))
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!);
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTocalidad)!);

        // Implementación de paginación
        if (query.PageIndex.HasValue && query.PageSize.HasValue)
        {
            Pagination = new ISpecification<FormularioRAR>.PaginationDetails
            {
                Skip = query.PageIndex.Value * query.PageSize.Value,
                Take = query.PageSize.Value
            };
        }

        // Ordenamiento múltiple
        if (!string.IsNullOrWhiteSpace(query.OrderBy))
        {
            var orderSet = new HashSet<ISpecification<FormularioRAR>.OrderDetails>();
            var fields = query.OrderBy.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var field in fields)
            {
                var trimmed = field.Trim();
                bool descending = trimmed.StartsWith("-");
                var property = descending ? trimmed.Substring(1) : trimmed;

                // Mapear el nombre del campo a la expresión correspondiente
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                Expression<Func<FormularioRAR, object>> expr = property switch
                {
                    nameof(FormularioRAR.InternoEstablecimiento) => x => x.InternoEstablecimiento,
                    nameof(FormularioRAR.FechaPresentacion) => x => x.FechaPresentacion,
                    nameof(FormularioRAR.CantTrabajadoresExpuestos) => x => x.CantTrabajadoresExpuestos,
                    nameof(FormularioRAR.CantTrabajadoresNoExpuestos) => x => x.CantTrabajadoresNoExpuestos,
                    nameof(FormularioRAR.FechaCreacion) => x => x.FechaCreacion,
                    nameof(FormularioRAR.InternoPresentacion) => x => x.InternoPresentacion,
                    nameof(FormularioRAR.Interno) => x => x.Interno,
                    _ => null
                };
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (expr != null)
                {
                    orderSet.Add(new ISpecification<FormularioRAR>.OrderDetails
                    {
                        By = expr,
                        Descending = descending
                    });
                }
            }

            if (orderSet.Count > 0)
                Order = orderSet;
        }
    }

    public FormRARSpec() : base()
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!);
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTocalidad)!);
    }

    public FormRARSpec(FormRARGetByIdQuery query) : base(x => x.Interno == query.Interno)
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!);
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTocalidad)!);
        AddInclude(x => x.Include(x => x.FormularioRARDetalle)!.ThenInclude(x => x.RefAgenteCausante)!); 
    }
}
