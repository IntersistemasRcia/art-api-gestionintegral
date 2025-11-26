using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Localidades.Queries.GetByCodPostal;

public class LocalidadesGetByCodPostalQuery : IRequest<IReadOnlyCollection<LocalidadVm>>
{
    public int CodPostal { get; set; }
}
