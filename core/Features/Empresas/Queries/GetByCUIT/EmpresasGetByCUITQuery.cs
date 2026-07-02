using core.Vms;
using MediatR;

namespace core.Features.Empresas.Queries.GetByCUIT;

public class EmpresasGetByCUITQuery : IRequest<EmpresaVm>
{
    public double CUIT { get; set; }
}
