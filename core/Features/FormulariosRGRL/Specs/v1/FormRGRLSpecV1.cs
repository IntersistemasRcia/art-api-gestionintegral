using core.Contracts;
using core.Features.FormulariosRGRL.Queries.GetBySpecs.v1;
using core.Models.FormulariosRGRL;
using core.Specification;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace core.Features.FormulariosRGRL.Specs.v1;

public class FormRGRLSpecV1 : BaseSpecification<RespuestaFormulario>
{
    public FormRGRLSpecV1(FormRGRLGetBySpecsV1Query query) : base (x =>
        (query.RolName == "Administrador" && (query.EmpresasId == null || !query.EmpresasId.Any())) || query.EmpresasId.Contains(x.RefEstablecimiento!.ReferenteDatos!.Interno) &&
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
}
