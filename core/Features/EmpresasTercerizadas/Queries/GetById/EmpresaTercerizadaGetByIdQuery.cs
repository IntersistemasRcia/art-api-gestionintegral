using core.Vms;
using MediatR;

namespace core.Features.EmpresasTercerizadas.Queries.GetById;

public class EmpresaTercerizadaGetByIdQuery : IRequest<EmpresaTercerizadaVm?>
{
    public int Id { get; set; }

    public EmpresaTercerizadaGetByIdQuery(int id)
    {
        Id = id;
    }
}
