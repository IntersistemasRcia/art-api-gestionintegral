using core.Vms;
using MediatR;

namespace core.Features.VEmpleadorSiniestros.Queries.GetAll;

public class VEmpleadorSiniestrosGetAllQuery : IRequest<IReadOnlyList<VSiniestrosEmpleadorVm>>
{
    public long CUIT { get; set; }
}
