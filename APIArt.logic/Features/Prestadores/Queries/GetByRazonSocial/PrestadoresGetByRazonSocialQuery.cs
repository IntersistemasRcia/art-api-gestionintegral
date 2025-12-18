using APIArt.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.Prestadores.Queries.GetByRazonSocial;

public class PrestadoresGetByRazonSocialQuery : IRequest<IReadOnlyCollection<PrestadorVm>>
{
    public string? RazonSocial { get; set; }
}
