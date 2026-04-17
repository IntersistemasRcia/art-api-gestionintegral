using core.Vms;
using MediatR;

namespace core.Features.Establecimientos.Commands.Patch
{
    public class EstablecimientosPatchCommand : IRequest<EstablecimientoVm>
    {
        public int Interno { get; }
        public EstablecimientoPatchVms Dto { get; }

        public EstablecimientosPatchCommand(int interno, EstablecimientoPatchVms dto)
        {
            Interno = interno;
            Dto = dto;
        }
    }
}
