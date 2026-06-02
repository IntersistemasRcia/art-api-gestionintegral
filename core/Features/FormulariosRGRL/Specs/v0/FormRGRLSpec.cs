using core.Contracts;
using core.Models.FormulariosRAR;
using core.Models.FormulariosRGRL;
using core.Specification;
using core.Features.FormulariosRGRL.Queries.GetById;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using core.Features.FormulariosRGRL.Queries.GetBySpecs.v0;

namespace core.Features.FormulariosRGRL.Specs.v0;

public class FormRGRLSpec : BaseSpecification<RespuestaFormulario>
{
    public FormRGRLSpec(FormRGRLGetBySpecsQuery query) : base (x =>
        (!query.CUIT.HasValue || x.RefEstablecimiento!.ReferenteDatos!.CUIT == query.CUIT) &&
        (!query.SoloCompletados.HasValue || query.SoloCompletados == false || x.CompletadoFechaHora != null))
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!);
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTLocalidad)!);
        AddInclude(x => x.Include(x => x.Formulario)!);        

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
                    _ => x => x.Interno // Ordenamiento por defecto si el campo no coincide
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

        // Implementación de paginación
        Pagination = new ISpecification<RespuestaFormulario>.PaginationDetails
        {
            Skip = (query.PageIndex - 1) * query.PageSize,
            Take = query.PageSize
        };
    }

    public FormRGRLSpec() : base()
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!);
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTLocalidad)!);
        AddInclude(x => x.Include(x => x.Formulario)!);
    }

    public FormRGRLSpec(FormRGRLGetByIdQuery query) : base(x => x.Interno == query.Interno)
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!);
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTLocalidad)!);
        AddInclude(x => x.Include(x => x.Formulario)!);
        AddInclude(x => x.Include(x => x.RespuestasCuestionario!).ThenInclude(x => x.Cuestionario)!);
        AddInclude(x => x.Include(x => x.RespuestasResponsable!));
        AddInclude(x => x.Include(x => x.RespuestasContratista!));
        AddInclude(x => x.Include(x => x.RespuestasGremio!));
    }
}
