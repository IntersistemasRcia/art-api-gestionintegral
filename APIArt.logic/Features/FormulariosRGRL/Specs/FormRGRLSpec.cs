using APIArt.core.Models.FormulariosRGRL;
using APIArt.core.Specification;
using APIArt.logic.Features.FormulariosRGRL.Queries.GetByCUIT;
using APIArt.logic.Features.FormulariosRGRL.Queries.GetById;
using Microsoft.EntityFrameworkCore;

namespace APIArt.logic.Features.FormulariosRGRL.Specs;

public class FormRGRLSpec : BaseSpecification<RespuestaFormulario>
{
    public FormRGRLSpec(FormRGRLGetByCUITQuery query) : base (x =>
        !query.CUIT.HasValue || x.RefEstablecimiento!.ReferenteDatos!.Cuit == query.CUIT)
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!);
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTocalidad)!);
        AddInclude(x => x.Include(x => x.Formulario)!);
    }

    public FormRGRLSpec() : base()
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!);
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTocalidad)!);
        AddInclude(x => x.Include(x => x.Formulario)!);
    }

    public FormRGRLSpec(FormulariosRGRLGetByIdQuery query) : base(x => x.Interno == query.Interno)
    {
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.ReferenteDatos)!);
        AddInclude(x => x.Include(x => x.RefEstablecimiento)!.ThenInclude(x => x.SRTocalidad)!);
        AddInclude(x => x.Include(x => x.Formulario)!);
        AddInclude(x => x.Include(x => x.RespuestasCuestionario!).ThenInclude(x => x.Cuestionario)!);
        AddInclude(x => x.Include(x => x.RespuestasResponsable!));
        AddInclude(x => x.Include(x => x.RespuestasContratista!));
        AddInclude(x => x.Include(x => x.RespuestasGremio!));
    }
}
