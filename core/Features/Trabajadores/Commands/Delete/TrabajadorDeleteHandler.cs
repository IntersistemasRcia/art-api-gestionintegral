using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.Trabajadores.Commands.Delete;

public class TrabajadorDeleteHandler
    : IRequestHandler<TrabajadorDeleteCommand, TrabajadorVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TrabajadorDeleteHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TrabajadorVm> Handle(
        TrabajadorDeleteCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<SvccTrabajador>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id)
            ?? throw new NotFoundException("Trabajador no encontrado");

        // Get presentation to validate it's still pending
        var presentacion = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.Interno == entity.PresentacionInterno)
            ?? throw new NotFoundException("Presentación no encontrada");

        if (presentacion.PresentacionFecha != null)
            throw new BadRequestException("No existe presentación pendiente");

        var vm = _mapper.Map<SvccTrabajador, TrabajadorVm>(entity);

        // Delete actividades and their exámenes first
        var actividades = await _unitOfWork.Repository<SvccActividad>()
            .GetAllAsync(x => x.TrabajadorInterno == entity.Interno);

        foreach (var act in actividades)
        {
            var examenes = await _unitOfWork.Repository<SvccExamenMedico>()
                .GetAllAsync(x => x.ActividadInterno == act.Interno);

            foreach (var ex in examenes)
                _unitOfWork.Repository<SvccExamenMedico>().Delete(ex);

            _unitOfWork.Repository<SvccActividad>().Delete(act);
        }

        _unitOfWork.Repository<SvccTrabajador>().Delete(entity);
        await _unitOfWork.CommitAsync();

        return vm;
    }
}
