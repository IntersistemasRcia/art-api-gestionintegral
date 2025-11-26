using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Paises.Queries;

public class PaisesGetAllQuery : IRequest<List<PaisVm>>
{

}
