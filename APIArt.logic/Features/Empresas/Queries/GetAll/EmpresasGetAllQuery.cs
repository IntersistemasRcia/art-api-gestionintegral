using APIArt.core.Vms;
using MediatR;

namespace APIArt.core.Features.Empresas.Queries.GetAll;

public class EmpresasGetAllQuery : IRequest<IReadOnlyList<EmpresaConEstadisticasVm>>
{
}
