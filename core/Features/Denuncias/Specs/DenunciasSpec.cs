using core.Contracts;
using core.Features.Denuncias.Queries.GetAll;
using core.Models.Denuncias;
using core.Specification;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Linq.Expressions;

namespace core.Features.Denuncias.Specs;

public class DenunciasSpec : BaseSpecification<Denuncia>
{
    public DenunciasSpec(DenunciasGetAllQuery query) : base()
    {
        AddInclude(x => x.Include(x => x.DenunciaCanalIngreso)!);
        AddInclude(x => x.Include(x => x.DenunciaSiniestros)!);

        Criteria = x => (query.RolName == "Administrador" && (query.EmpCuit == null || !query.EmpCuit.Any())) || query.EmpCuit.Contains((long)x.EmpCuit)
            && (string.IsNullOrEmpty(query.Estado) || x.DenunciaSiniestros.OrderByDescending(y => y.UpdatedAt).FirstOrDefault().Estado == query.Estado)
            && (query.Tipo == DenunciaTipoFiltro.Todas
                || (query.Tipo == DenunciaTipoFiltro.PreDenuncias && x.NroPreDenuncia != 0)
                || (query.Tipo == DenunciaTipoFiltro.DenunciasRegistradas && x.NroPreDenuncia == 0));

        Pagination = new ISpecification<Denuncia>.PaginationDetails
        {
            Skip = (query.PageIndex - 1) * query.PageSize,
            Take = query.PageSize
        };

        if (!string.IsNullOrWhiteSpace(query.OrderBy))
        {
            var orderSet = new HashSet<ISpecification<Denuncia>.OrderDetails>();
            var fields = query.OrderBy.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var field in fields)
            {
                var trimmed = field.Trim();
                bool descending = trimmed.StartsWith("-");
                var property = descending ? trimmed.Substring(1) : trimmed;

                // Mapear el nombre del campo a la expresión correspondiente
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                Expression<Func<Denuncia, object>> expr = property switch
                {
                    nameof(Denuncia.Interno) => x => x.Interno,
                    nameof(Denuncia.CreatedAt) => x => x.CreatedAt,                    
                    _ => null
                };
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

                if (expr != null)
                {
                    orderSet.Add(new ISpecification<Denuncia>.OrderDetails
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

    public DenunciasSpec(int interno)
        : base(x => x.Interno == interno)
    {
        AddInclude(x => x.Include(x => x.DenunciaSiniestros)!);
        AddInclude(x => x.Include(x => x.DenunciaCanalIngreso)!);
        AddInclude(x => x.Include(x => x.DenunciaContactoInicial)!);
        AddInclude(x => x.Include(x => x.DenunciaEstadoTrabajador)!);
        AddInclude(x => x.Include(x => x.DenunciaInstancia)!.ThenInclude(x => x.DenunciaInstanciaImagenes)!);
    }
}
