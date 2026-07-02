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
    (x.Denuncia == query.DenunciaNro) && 
    (string.IsNullOrEmpty(query.Tipo) || x.TipoInstancia == query.Tipo) &&
    ((string.IsNullOrEmpty(query.AutorizacionEstado) && query.AutorizacionEstado != "Todos") || x.AutorizacionEstado == AutorizacionEstado(query.AutorizacionEstado)) &&
    (query.VerTodas == true || query.CreatedBy.Contains(x.CreatedBy))
    )
    {
        AddInclude(x => x.Include(x => x.DenunciaInstanciaImagenes)!);
    }

    private static string AutorizacionEstado(string estado)
    {
        return estado switch
        {
            "Pendientes" => "X",
            "Pre autorizados" => "P",
            "Autorizados" => "A",
            "Rechazados" => "R",
            _ => string.Empty
        };
    }
}
