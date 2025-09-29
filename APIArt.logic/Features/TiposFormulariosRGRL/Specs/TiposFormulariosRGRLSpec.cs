using APIArt.core.Models.FormulariosRGRL;
using APIArt.core.Specification;
using Microsoft.EntityFrameworkCore;

namespace APIArt.logic.Features.Formularios.Specs;

public class TiposFormulariosRGRLSpec : BaseSpecification<Formulario>
{
    public TiposFormulariosRGRLSpec() : base()
    {
        AddInclude(f => f.Include(x => x.Secciones)!.ThenInclude(x => x.Cuestionarios)!);
    }

    public TiposFormulariosRGRLSpec(int id) : base(x => x.Interno == id)
    {
        AddInclude(f => f.Include(x => x.Secciones)!.ThenInclude(x => x.Cuestionarios)!);
    }
}
