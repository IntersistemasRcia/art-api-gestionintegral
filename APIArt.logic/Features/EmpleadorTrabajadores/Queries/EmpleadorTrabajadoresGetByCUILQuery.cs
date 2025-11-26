using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.EmpleadorTrabajadores.Queries;

public class EmpleadorTrabajadoresGetByCUILQuery : IRequest<IReadOnlyCollection<EmpleadorTrabajadorVm>>
{
    public double CUIL { get; set; }
}
