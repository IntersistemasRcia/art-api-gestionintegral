using APIArt.core.Models;
using ArtApiGestionIntegral.core.Vms;
using MediatR;


namespace ArtApiGestionIntegral.logic.Features.SRTComercializadores.Queries.GetAll;

public class SRTComercializadoresGetAllQuery : IRequest<IReadOnlyList<VComercializador>>
{
    public long? CUIL { get; set; }
    public string? ComercializadoresOrganizadoresInternos { get; set; }
}
