using core.Specification;
using core.Features.SRTPolizas.Queries.GetAll;
using core.Models.SRT;
using Microsoft.EntityFrameworkCore;
using core.Features.SRTPolizas.Queries.GetAllAcotado;

namespace core.Features.SRTPolizas.Specs;

public class SRTPolizasSpec : BaseSpecification<SRTPoliza>
{
    List<int> comercializadoresInternos = new List<int>();

    public SRTPolizasSpec(SRTPolizasGetAllQuery query) 
    {
        AddInclude(x => x.Include(y => y.SRTComercializador)!.ThenInclude(y => y.ReferenteDatos)!);
        AddInclude(x => x.Include(y => y.SRTComercializadorAsociado)!);
        AddInclude(x => x.Include(y => y.FirmanteArt)!);
        AddInclude(x => x.Include(y => y.FirmanteEmpleador)!);

        query.ComercializadoresInternos?.Split(',').ToList().ForEach(x =>
        {
            if (int.TryParse(x, out int val))
            {
                comercializadoresInternos.Add(val);
            }
        });

        Criteria = x => (!query.CUIT.HasValue || x.Cuit == query.CUIT) &&
                        (comercializadoresInternos.Count == 0 || comercializadoresInternos.Contains(x.SRTComercializadorInterno.Value));
    }

    public SRTPolizasSpec(SRTPolizasGetAllAcotadoQuery query)
    {
        AddInclude(x => x.Include(y => y.SRTComercializador)!.ThenInclude(y => y.ReferenteDatos)!);
        AddInclude(x => x.Include(y => y.SRTComercializadorAsociado)!);
        AddInclude(x => x.Include(y => y.FirmanteArt)!);
        AddInclude(x => x.Include(y => y.FirmanteEmpleador)!);

        query.ComercializadoresInternos?.Split(',').ToList().ForEach(x =>
        {
            if (int.TryParse(x, out int val))
            {
                comercializadoresInternos.Add(val);
            }
        });

        Criteria = x => (!query.CUIT.HasValue || x.Cuit == query.CUIT) &&
                        (comercializadoresInternos.Count == 0 || comercializadoresInternos.Contains(x.SRTComercializadorInterno.Value));
    }
}
