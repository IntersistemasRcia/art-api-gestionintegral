using core.Vms;
using MediatR;

namespace core.Features.Prestadores.Queries.GetAll;

public class PrestadoresGetAllQuery : IRequest<IReadOnlyCollection<PrestadorVm>>
{

}
