using core.Vms;
using MediatR;

namespace core.Features.Paises.Queries.GetAll;

public class PaisesGetAllQuery : IRequest<List<PaisVm>>
{

}
