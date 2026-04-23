using core.Vms;
using MediatR;

namespace core.Features.Localidades.Queries.GetByCodigo;

public class LocalidadesGetByCodigoQuery : IRequest<LocalidadVm>
{
    public int Codigo { get; set; }
}
