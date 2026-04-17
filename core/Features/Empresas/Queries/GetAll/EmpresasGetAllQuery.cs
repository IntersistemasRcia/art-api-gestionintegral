using core.Vms;
using MediatR;

namespace core.Features.Empresas.Queries.GetAll;

public class EmpresasGetAllQuery : IRequest<IReadOnlyList<EmpresaConEstadisticasVm>>
{
}
