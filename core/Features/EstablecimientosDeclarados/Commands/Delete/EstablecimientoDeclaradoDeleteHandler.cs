using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.EstablecimientosDeclarados.Commands.Delete;

public class EstablecimientoDeclaradoDeleteHandler
    : IRequestHandler<EstablecimientoDeclaradoDeleteCommand, EstablecimientoDeclaradoVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EstablecimientoDeclaradoDeleteHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<EstablecimientoDeclaradoVm> Handle(
        EstablecimientoDeclaradoDeleteCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<SvccEstablecimientoDeclarado>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id)
            ?? throw new NotFoundException($"No existe el Establecimiento Declarado {request.Id}");

        var presentacionId = entity.PresentacionInterno ?? 0;
        var presentacion = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.Interno == presentacionId);

        if (presentacion == null || presentacion.PresentacionFecha != null)
            throw new BadRequestException("No existe presentación pendiente");

        var vm = _mapper.Map<EstablecimientoDeclaradoVm>(entity);

        // Delete children by ID association
        var puestos = await _unitOfWork.Repository<SvccPuesto>()
            .GetAllAsync(p => p.EstablecimientoDeclaradoInterno == entity.Interno);
        foreach (var p in puestos)
            _unitOfWork.Repository<SvccPuesto>().Delete(p);

        var sectores = await _unitOfWork.Repository<SvccSector>()
            .GetAllAsync(s => s.EstablecimientoDeclaradoInterno == entity.Interno);
        foreach (var s in sectores)
            _unitOfWork.Repository<SvccSector>().Delete(s);

        var responsables = await _unitOfWork.Repository<SvccResponsable>()
            .GetAllAsync(r => r.EstablecimientoDeclaradoInterno == entity.Interno);
        foreach (var r in responsables)
            _unitOfWork.Repository<SvccResponsable>().Delete(r);

        var contratistas = await _unitOfWork.Repository<SvccContratistum>()
            .GetAllAsync(c => c.EstablecimientoDeclaradoInterno == entity.Interno);
        foreach (var c in contratistas)
            _unitOfWork.Repository<SvccContratistum>().Delete(c);

        _unitOfWork.Repository<SvccEstablecimientoDeclarado>().Delete(entity);
        await _unitOfWork.CommitAsync();

        return vm;
    }
}
