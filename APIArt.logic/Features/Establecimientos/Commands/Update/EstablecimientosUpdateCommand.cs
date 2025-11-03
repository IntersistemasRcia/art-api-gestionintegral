using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Establecimientos.Commands.Update;

public record EstablecimientosUpdateCommand(int Interno, EstablecimientoUpdateVms Dto)
    : IRequest<EstablecimientoVm>;