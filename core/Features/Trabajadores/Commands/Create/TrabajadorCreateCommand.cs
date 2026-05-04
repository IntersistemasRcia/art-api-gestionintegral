using core.Vms;
using MediatR;

namespace core.Features.Trabajadores.Commands.Create;

public class TrabajadorCreateCommand : IRequest<TrabajadorVm>
{
    public int PresentacionId { get; set; }

    public double? Cuil { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }    

    public DateTime? FechaIngreso { get; set; }

    public IReadOnlyList<ActividadVm>? Actividades { get; set; }
}
