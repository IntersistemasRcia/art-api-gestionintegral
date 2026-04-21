using core.Vms;
using MediatR;

namespace core.Features.SRTLocalidades.Queries.GetByCodigo;

public class SRTLocalidadesGetByCodigoQuery : IRequest<SRTLocalidadVm?>
{
    public string Codigo { get; set; } = null!;
}
