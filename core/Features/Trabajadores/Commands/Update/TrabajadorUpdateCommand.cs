using core.Vms;
using MediatR;

namespace core.Features.Trabajadores.Commands.Update;

public class TrabajadorUpdateCommand : IRequest<TrabajadorVm>
{
    public int Id { get; set; }

    public double? Cuil { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }    

    public DateTime? FechaIngreso { get; set; }

    public IReadOnlyList<ActividadVm>? Actividades { get; set; }
}
