using APIArt.core.Models;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.EmpleadorPagosComercializador.Queries.GetAll;

public class EmpleadorPagosComercializadorGetAllQuery : IRequest<IReadOnlyList<VEmpleadorPagosComercializador>>
{
    public int? Periodo { get; set; }

    public string? ComercializadoresInternos { get; set; }    
}
