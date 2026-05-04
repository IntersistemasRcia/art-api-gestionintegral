using core.Vms;
using MediatR;

namespace core.Features.EmpresasTercerizadas.Commands.Delete;

public class EmpresaTercerizadaDeleteCommand : IRequest<EmpresaTercerizadaVm>
{
    public int Id { get; set; }

    public EmpresaTercerizadaDeleteCommand(int id)
    {
        Id = id;
    }
}
