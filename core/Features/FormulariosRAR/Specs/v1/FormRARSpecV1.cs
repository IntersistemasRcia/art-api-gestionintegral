using core.Contracts;
using core.Features.FormulariosRAR.Queries.GetBySpecs.v1;
using core.Models.FormulariosRAR;
using core.Specification;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Linq.Expressions;

namespace core.Features.FormulariosRAR.Specs.v1;

public class FormRARSpecV1 : BaseSpecification<FormularioRAR>
{
    public FormRARSpecV1(FormRARGetBySpecsV1Query query) : base(x =>
        (query.RolName == "Administrador" && (query.EmpresasId == null || !query.EmpresasId.Any())) || query.EmpresasId.Contains(x.RefEstablecimiento!.ReferenteDatos!.Interno)
        && (!query.FechaPresentacion.HasValue || x.FechaPresentacion == query.FechaPresentacion.Value)
        && (!query.RefEstablecimientoId.HasValue || x.InternoEstablecimiento == query.RefEstablecimientoId.Value))
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!.ThenInclude(x => x.RefEmpleador));
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTLocalidad)!);        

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

        Pagination = new ISpecification<FormularioRAR>.PaginationDetails
        {
            Skip = (query.PageIndex - 1) * query.PageSize,
            Take = query.PageSize
        };
    }

    public FormRARSpecV1() : base()
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!);
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTLocalidad)!);
    }

    //public FormRARSpecV1(FormRARGetByIdQuery query) : base(x => x.Interno == query.Interno)
    //{
    //    AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!.ThenInclude(x => x.RefEmpleador)!);
    //    AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTLocalidad)!);
    //    AddInclude(x => x.Include(x => x.FormularioRARDetalle)!.ThenInclude(x => x.RefAgenteCausante)!);
    //}
}
