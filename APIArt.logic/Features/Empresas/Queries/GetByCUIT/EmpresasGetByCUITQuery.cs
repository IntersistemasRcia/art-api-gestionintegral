using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Empresas.Queries.GetByCUIT;

public class EmpresasGetByCUITQuery : IRequest<EmpresaVm>
{
    public double CUIT { get; set; }
}
