using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Empresas.Queries.GetById;

public class EmpresasGetByIdQuery : IRequest<EmpresaVm>
{
    public int Id { get; set; }

    public EmpresasGetByIdQuery(int id)
    {
        Id = id;
    }
}
