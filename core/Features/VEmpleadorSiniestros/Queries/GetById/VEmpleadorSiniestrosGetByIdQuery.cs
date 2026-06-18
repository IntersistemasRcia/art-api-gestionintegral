using core.Vms;
using MediatR;

namespace core.Features.VEmpleadorSiniestros.Queries.GetById;

public class VEmpleadorSiniestrosGetByIdQuery : IRequest<VSiniestrosEmpleadorVm>
{
    public int Id { get; set; }
}
