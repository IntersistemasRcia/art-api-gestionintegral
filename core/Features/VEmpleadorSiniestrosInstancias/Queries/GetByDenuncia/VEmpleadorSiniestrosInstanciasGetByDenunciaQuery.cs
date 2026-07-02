using core.Vms;
using MediatR;

namespace core.Features.VEmpleadorSiniestrosInstancias.Queries.GetByDenuncia;

public class VEmpleadorSiniestrosInstanciasGetByDenunciaQuery : IRequest<IReadOnlyList<VSiniestrosEmpleadorInstanciaVm>>
{
    public double DenunciaNro { get; set; }
}
