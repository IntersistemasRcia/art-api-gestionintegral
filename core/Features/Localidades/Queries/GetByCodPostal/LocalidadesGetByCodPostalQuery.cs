using core.Vms;
using MediatR;

namespace core.Features.Localidades.Queries.GetByCodPostal;

public class LocalidadesGetByCodPostalQuery : IRequest<IReadOnlyCollection<LocalidadVm>>
{
    public int CodPostal { get; set; }
}
