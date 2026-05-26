using core.Models;
using ArtApiGestionIntegral.core.Vms;
using MediatR;


namespace core.Features.SRTComercializadores.Queries.GetAll;

public class SRTComercializadoresGetAllQuery : IRequest<IReadOnlyList<SRTComercializadorVm>>
{
    public long? CUIL { get; set; }

    public string? ComercializadoresOrganizadoresInternos { get; set; }
}
