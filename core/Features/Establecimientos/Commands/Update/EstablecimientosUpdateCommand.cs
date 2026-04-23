using core.Vms;
using MediatR;

namespace core.Features.Establecimientos.Commands.Update;

public record EstablecimientosUpdateCommand(int Interno, EstablecimientoUpdateVms Dto)
    : IRequest<EstablecimientoVm>;