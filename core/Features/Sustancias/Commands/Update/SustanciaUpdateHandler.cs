using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.Sustancias.Commands.Update;

public class SustanciaUpdateHandler
    : IRequestHandler<SustanciaUpdateCommand, SustanciaVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SustanciaUpdateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<SustanciaVm> Handle(
        SustanciaUpdateCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<SvccSustancium>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id)
            ?? throw new NotFoundException("Sustancia no encontrada");

        // Get presentation to validate it's still pending
        var presentacion = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.Interno == entity.PresentacionInterno)
            ?? throw new NotFoundException("Presentación no encontrada");

        if (presentacion.PresentacionFecha != null)
            throw new BadRequestException("No existe presentación pendiente");

        // Update base properties
        entity.IdEstablecimientoEmpresa = request.IdEstablecimientoEmpresa;
        entity.IdSustancia = request.IdSustancia;
        entity.NombreComercial = request.NombreComercial;
        entity.CantidadAnual = request.CantidadAnual;
        entity.IdUnidadDeMedida = request.IdUnidadDeMedida;

        await _unitOfWork.Repository<SvccSustancium>().UpdateAsync(entity, true);

        return _mapper.Map<SvccSustancium, SustanciaVm>(entity);
    }
}
