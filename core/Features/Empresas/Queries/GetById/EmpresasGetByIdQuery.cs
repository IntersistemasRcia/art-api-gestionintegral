using core.Vms;
using MediatR;

namespace core.Features.Empresas.Queries.GetById;

public class EmpresasGetByIdQuery : IRequest<EmpresaVm>
{
    public int Id { get; set; }

    public EmpresasGetByIdQuery(int id)
    {
        Id = id;
    }
}
