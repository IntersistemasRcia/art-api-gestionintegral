using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.EmpresasTercerizadas.Commands.Update;

public class EmpresaTercerizadaUpdateHandler
    : IRequestHandler<EmpresaTercerizadaUpdateCommand, EmpresaTercerizadaVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EmpresaTercerizadaUpdateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<EmpresaTercerizadaVm> Handle(
        EmpresaTercerizadaUpdateCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<SvccEmpresaTercerizadum>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id)
            ?? throw new NotFoundException($"No existe la Empresa Tercerizada {request.Id}");

        var presentacionId = entity.PresentacionInterno ?? 0;
        var presentacion = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.Interno == presentacionId);

        if (presentacion == null || presentacion.PresentacionFecha != null)
            throw new BadRequestException("No existe presentación pendiente");

        entity.IdEmpresaTercerizada = request.IdEmpresaTercerizada;
        entity.IdEstablecimientoEmpresa = request.IdEstablecimientoEmpresa;
        entity.Cuit = request.CUIT;
        entity.Ciiu = request.CIIU;
        entity.CantidadTrabajadores = request.CantidadTrabajadores;
        entity.EmpleadorCuit = presentacion.EmpleadorCuit;
        entity.PresentacionInterno = presentacion.Interno;

        await _unitOfWork.Repository<SvccEmpresaTercerizadum>().UpdateAsync(entity, true);

        return _mapper.Map<EmpresaTercerizadaVm>(entity);
    }
}
