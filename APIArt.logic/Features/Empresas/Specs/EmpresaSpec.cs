using APIArt.core.Features.Empresas.Queries.GetAll;
using APIArt.core.Models;
using APIArt.core.Specification;
using Microsoft.EntityFrameworkCore;

namespace APIArt.logic.Features.Empresas.Specs;

public class EmpresaSpec : BaseSpecification<ReferenteDato>
{
    public EmpresaSpec(EmpresasGetAllQuery query) : base ()
    {
        AddInclude(x => x.Include(x => x.RefEmpleador)!);
    }
}
