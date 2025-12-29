using APIArt.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.Prestadores.Queries.GetAll;

public class PrestadoresGetAllQuery : IRequest<IReadOnlyCollection<PrestadorVm>>
{

}
