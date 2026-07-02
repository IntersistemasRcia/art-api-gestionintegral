using core.Vms;
using MediatR;

namespace core.Features.Prestadores.Queries.GetByRazonSocial;

public class PrestadoresGetByRazonSocialQuery : IRequest<IReadOnlyCollection<PrestadorVm>>
{
    public string? RazonSocial { get; set; }
}
