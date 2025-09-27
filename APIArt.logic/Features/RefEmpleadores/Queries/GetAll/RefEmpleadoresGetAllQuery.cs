using APIArt.core.Vms;
using MediatR;

namespace APIArt.core.Features.RefEmpleadores.Queries.GetAll;

public class RefEmpleadoresGetAllQuery : IRequest<IReadOnlyList<RefEmpleadorVm>>
{
}
