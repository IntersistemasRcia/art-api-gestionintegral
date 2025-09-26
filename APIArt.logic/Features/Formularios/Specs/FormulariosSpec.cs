using APIArt.core.Models.FormulariosRGRL;
using APIArt.core.Specification;
using Microsoft.EntityFrameworkCore;

namespace APIArt.logic.Features.Formularios.Specs;

public class FormulariosSpec : BaseSpecification<Formulario>
{
    public FormulariosSpec() : base()
    {
        AddInclude(f => f.Include(x => x.Secciones));
    }    
}
