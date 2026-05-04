using core.Vms;
using MediatR;

namespace core.Features.Presentaciones.Commands.Create;

public class PresentacionCreateCommand : IRequest<PresentacionVm>
{
    public double EmpleadorCuit { get; set; }

    public int? IdPresentacion { get; set; }

    public int? NumeroDePoliza { get; set; }

    public int? IdMotivo { get; set; }

    public int? Version { get; set; }

    public string? Observaciones { get; set; }
}
