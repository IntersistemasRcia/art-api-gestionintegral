using core.Specification;
using core.Features.SRTComercializadores.Queries.GetAll;
using core.Models.SRT;
using Microsoft.EntityFrameworkCore;
using core.Features.SRTComercializadores.Queries.GetById;
using core.Helpers;

namespace core.Features.SRTComercializadores.Specs;

public class SRTComercializadoresSpec : BaseSpecification<SRTComercializador>
{
    private List<int> comercializadoresOrganizadoresInternos = [];
    public SRTComercializadoresSpec(SRTComercializadoresGetAllQuery query) : base()
    {
        AddInclude(x => x.Include(y => y.ComercializadorAsociados.RegistrosVigentesActivos())!);
        AddInclude(x => x.Include(y => y.ReferenteDatos)!);
        if (!string.IsNullOrEmpty(query.ComercializadoresOrganizadoresInternos))
        {
            query.ComercializadoresOrganizadoresInternos?.Split(',').ToList().ForEach(x =>
            {
                if (int.TryParse(x, out int val))
                {
                    comercializadoresOrganizadoresInternos.Add(val);
                }
            });
        }

        Criteria = x =>
        (!query.CUIL.HasValue || x.Cuil == query.CUIL) &&
        (string.IsNullOrEmpty(query.ComercializadoresOrganizadoresInternos) || x.ComercializadorAsociados.Any(ca => comercializadoresOrganizadoresInternos.Contains(ca.AsociadoId) && ca.Tipo == "Organizador"));
    }

    public SRTComercializadoresSpec(SRTComercializadorGetByIdQuery query) : base(x => x.Interno == query.Id)
    {
        AddInclude(x => x.Include(y => y.ComercializadorAsociados.RegistrosVigentesActivos())!);
        AddInclude(x => x.Include(y => y.ReferenteDatos)!);        
    }
}
