using core.Features.Empresas.Queries.GetAll;
using core.Models;
using core.Specification;
using core.Features.Empresas.Queries.GetByCUIT;
using core.Features.Empresas.Queries.GetById;
using Microsoft.EntityFrameworkCore;

namespace core.Features.Empresas.Specs;

public class EmpresaSpec : BaseSpecification<ReferenteDato>
{
    public EmpresaSpec(EmpresasGetAllQuery query) : base ()
    {
        AddInclude(x => x.Include(x => x.RefEmpleador)!);
    }

    public EmpresaSpec(EmpresasGetByCUITQuery query) : base(x => x.CUIT == query.CUIT)
    {
        AddInclude(x => x.Include(x => x.RefEmpleador)!);
    }

    public EmpresaSpec(EmpresasGetByIdQuery query) : base(x => x.Interno == query.Id)
    {
        AddInclude(x => x.Include(x => x.RefEmpleador)!);
    }
}
