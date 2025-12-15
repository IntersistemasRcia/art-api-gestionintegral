using APIArt.core.Vms;
using MediatR;
namespace ArtApiGestionIntegral.logic.Features.Localidades.Queries.GetByNombre;

public class LocalidadesGetByNombreQuery : IRequest<IReadOnlyList<LocalidadVm>>
{
    public string? Nombre { get; set; }   
}
