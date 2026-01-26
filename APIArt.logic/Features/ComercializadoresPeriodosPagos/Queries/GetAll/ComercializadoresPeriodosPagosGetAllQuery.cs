using APIArt.core.Models;
using ArtApiGestionIntegral.core.Vms;
using MediatR;


namespace ArtApiGestionIntegral.logic.Features.ComercializadoresPeriodosPagos.Queries.GetAll;

public class ComercializadoresPeriodosPagosGetAllQuery : IRequest<IReadOnlyList<VComercializadorPeriodosPago>>
{
    public string? ComercializadoresInternos { get; set; }    
}
