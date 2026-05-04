using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.Trabajadores.Commands.Update;

public class TrabajadorUpdateHandler
    : IRequestHandler<TrabajadorUpdateCommand, TrabajadorVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TrabajadorUpdateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TrabajadorVm> Handle(
        TrabajadorUpdateCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<SvccTrabajador>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id)
            ?? throw new NotFoundException("Trabajador no encontrado");

        var presentacion = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.Interno == entity.PresentacionInterno)
            ?? throw new NotFoundException("Presentación no encontrada");

        if (presentacion.PresentacionFecha != null)
            throw new BadRequestException("No existe presentación pendiente");

        entity.Cuil = request.Cuil;
        entity.IdEstablecimientoEmpresa = request.IdEstablecimientoEmpresa;        
        entity.FechaIngreso = request.FechaIngreso.HasValue ? DateOnly.FromDateTime(request.FechaIngreso.Value) : null;

        await UpdateActividades(entity, request.Actividades);
        await _unitOfWork.Repository<SvccTrabajador>().UpdateAsync(entity, true);

        return _mapper.Map<SvccTrabajador, TrabajadorVm>(entity);
    }

    private async Task UpdateActividades(SvccTrabajador entity, IReadOnlyList<ActividadVm>? requestActividades)
    {
        // Get current actividades from DB
        var currentActividades = await _unitOfWork.Repository<SvccActividad>()
            .GetAllAsync(x => x.TrabajadorInterno == entity.Interno);

        var requestIds = requestActividades?.Where(a => a.Interno > 0).Select(a => a.Interno).ToHashSet() ?? new HashSet<int>();

        // Delete removed
        foreach (var a in currentActividades.Where(a => !requestIds.Contains(a.Interno)).ToList())
        {
            // Delete exámenes médicos first
            var examenes = await _unitOfWork.Repository<SvccExamenMedico>()
                .GetAllAsync(x => x.ActividadInterno == a.Interno);

            foreach (var ex in examenes)
                _unitOfWork.Repository<SvccExamenMedico>().Delete(ex);

            _unitOfWork.Repository<SvccActividad>().Delete(a);
        }

        // Add new
        if (requestActividades != null)
        {
            foreach (var vm in requestActividades.Where(a => a.Interno == 0))
            {
                var newAct = new SvccActividad
                {
                    TrabajadorInterno = entity.Interno,
                    IdActividad = vm.IdActividad,                    
                };
                await _unitOfWork.Repository<SvccActividad>().AddAsync(newAct, true);
            }
        }
    }
}

