using core.Vms;
using MediatR;

namespace core.Features.SRTLocalidades.Queries.GetById;

public class SRTLocalidadesGetByIdQuery : IRequest<SRTLocalidadVm?>
{
    public int Id { get; set; }
}
