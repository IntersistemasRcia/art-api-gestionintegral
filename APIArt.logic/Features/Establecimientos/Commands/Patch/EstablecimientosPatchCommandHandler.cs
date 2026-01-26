using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Establecimientos.Commands.Patch
{
    public class EstablecimientosPatchCommandHandler
        : IRequestHandler<EstablecimientosPatchCommand, EstablecimientoVm>
    {
        private readonly IUnitOfWork _uow;
        public EstablecimientosPatchCommandHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<EstablecimientoVm> Handle(EstablecimientosPatchCommand request, CancellationToken ct)
        {
            var repo = _uow.Repository<RefEstablecimiento>();
            var entity = await repo.GetFirstOrDefaultAsync(request.Interno);
            if (entity is null)
                throw new NotFoundException($"No existe Establecimiento Interno={request.Interno}");

            if (request.Dto.Superficie.HasValue)
                entity.Superficie = request.Dto.Superficie;
            if (request.Dto.CantTrabajadores.HasValue)
                entity.CantTrabajadores = request.Dto.CantTrabajadores;

            await repo.UpdateAsync(entity);
            await _uow.CommitAsync();

            return new EstablecimientoVm
            {
                Interno = entity.Interno,
                CUIT = entity.CUIT ?? 0,
                NroSucursal = entity.NroSucursal ?? 0,
                Nombre = entity.Nombre,
                DomicilioCalle = entity.DomicilioCalle,
                DomicilioNro = entity.DomicilioNro,
                Superficie = entity.Superficie ?? 0,
                CantTrabajadores = entity.CantTrabajadores ?? 0,
                EstadoAccion = entity.EstadoAccion,
                EstadoFecha = entity.EstadoFecha ?? 0,
                EstadoSituacion = entity.EstadoSituacion,
                BajaMotivo = entity.BajaMotivo ?? 0,
                Localidad = entity.SRTLocalidad?.Nombre,
                Provincia = entity.SRTLocalidad?.NombreProvincia,
                Codigo = entity.Codigo ?? 0,
                Numero = entity.Numero ?? 0,
                CodEstabEmpresa = entity.CodEstabEmpresa ?? 0,
                CIIU = entity.Ciiu ?? 0
            };
        }
    }
}

