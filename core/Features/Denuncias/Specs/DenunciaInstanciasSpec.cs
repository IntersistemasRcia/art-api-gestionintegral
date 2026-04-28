using core.Features.Denuncias.Queries.GetDenunciasEvoluciones;
using core.Models.Denuncias;
using core.Specification;
using Microsoft.EntityFrameworkCore;

namespace core.Features.Denuncias.Specs;

public class DenunciaInstanciasSpec : BaseSpecification<DenunciaInstancia>
{
    public DenunciaInstanciasSpec(int interno)
        : base(x => x.Interno == interno)
    {
        AddInclude(x => x.Include(x => x.DenunciaInstanciaImagenes)!);
    }

    public DenunciaInstanciasSpec(DenunciaEvolucionesQuery query) : base(x => 
    (x.Denuncia == query.DenunciaId) && (string.IsNullOrEmpty(query.Tipo) || x.TipoInstancia == query.Tipo)
    )
    {
        AddInclude(x => x.Include(x => x.DenunciaInstanciaImagenes)!);
    }
}
