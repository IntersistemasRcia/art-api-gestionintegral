using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Prestadores.Queries;

public class PrestadoresGetByRazonSocialQuery : IRequest<IReadOnlyCollection<PrestadorVm>>
{
    public string? RazonSocial { get; set; }
}
