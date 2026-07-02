using core.Vms;
using MediatR;
namespace core.Features.Localidades.Queries.GetByNombre;

public class LocalidadesGetByNombreQuery : IRequest<IReadOnlyList<LocalidadVm>>
{
    public string? Nombre { get; set; }   
}
