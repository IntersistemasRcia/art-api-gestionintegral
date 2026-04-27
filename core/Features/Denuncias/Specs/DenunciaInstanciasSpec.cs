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

    public DenunciaInstanciasSpec(int denunciaId, bool byDenuncia)
        : base(x => x.Denuncia == denunciaId)
    {
        AddInclude(x => x.Include(x => x.DenunciaInstanciaImagenes)!);
    }
}
