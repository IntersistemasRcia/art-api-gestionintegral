using APIArt.core.Contracts;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Models.FormulariosRGRL;
using APIArt.core.Specification;
using APIArt.logic.Features.FormulariosRGRL.Queries.GetByCUIT;
using APIArt.logic.Features.FormulariosRGRL.Queries.GetById;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace APIArt.logic.Features.FormulariosRGRL.Specs;

public class FormRGRLSpec : BaseSpecification<RespuestaFormulario>
{
    public FormRGRLSpec(FormRGRLGetBySpecsQuery query) : base (x =>
        !query.CUIT.HasValue || x.RefEstablecimiento!.ReferenteDatos!.CUIT == query.CUIT)
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!);
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTocalidad)!);
        AddInclude(x => x.Include(x => x.Formulario)!);

        // Implementación de paginación
        if (query.PageIndex.HasValue && query.PageSize.HasValue)
        {
            Pagination = new ISpecification<RespuestaFormulario>.PaginationDetails
            {
                Skip = (query.PageIndex.Value-1) * query.PageSize.Value,
                Take = query.PageSize.Value
            };
        }

        // Ordenamiento múltiple
        if (!string.IsNullOrWhiteSpace(query.OrderBy))
        {
            var orderSet = new HashSet<ISpecification<RespuestaFormulario>.OrderDetails>();
            var fields = query.OrderBy.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var field in fields)
            {
                var trimmed = field.Trim();
                bool descending = trimmed.StartsWith("-");
                var property = descending ? trimmed.Substring(1) : trimmed;

                // Mapear el nombre del campo a la expresión correspondiente
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                Expression<Func<RespuestaFormulario, object>> expr = property switch
                {
                    nameof(RespuestaFormulario.InternoEstablecimiento) => x => x.InternoEstablecimiento,
                    nameof(RespuestaFormulario.CreacionFechaHora) => x => x.CreacionFechaHora,
                    nameof(RespuestaFormulario.NotificacionFecha) => x => x.NotificacionFecha,
                    nameof(RespuestaFormulario.FechaSrt) => x => x.FechaSrt,
                    nameof(RespuestaFormulario.CompletadoFechaHora) => x => x.CompletadoFechaHora,
                    nameof(RespuestaFormulario.InternoFormulario) => x => x.InternoFormulario,
                    _ => null
                };
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (expr != null)
                {
                    orderSet.Add(new ISpecification<RespuestaFormulario>.OrderDetails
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

    public FormRGRLSpec() : base()
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!);
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTocalidad)!);
        AddInclude(x => x.Include(x => x.Formulario)!);
    }

    public FormRGRLSpec(FormRGRLGetByIdQuery query) : base(x => x.Interno == query.Interno)
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!);
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTocalidad)!);
        AddInclude(x => x.Include(x => x.Formulario)!);
        AddInclude(x => x.Include(x => x.RespuestasCuestionario!).ThenInclude(x => x.Cuestionario)!);
        AddInclude(x => x.Include(x => x.RespuestasResponsable!));
        AddInclude(x => x.Include(x => x.RespuestasContratista!));
        AddInclude(x => x.Include(x => x.RespuestasGremio!));
    }
}
