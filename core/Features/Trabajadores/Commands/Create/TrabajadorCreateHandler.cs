using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.Trabajadores.Commands.Create;

public class TrabajadorCreateHandler
    : IRequestHandler<TrabajadorCreateCommand, TrabajadorVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TrabajadorCreateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TrabajadorVm> Handle(
        TrabajadorCreateCommand request, CancellationToken cancellationToken)
    {
        if (request.PresentacionId <= 0)
            throw new BadRequestException("PresentacionId is required");

        // Get presentation
        var presentacion = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.PresentacionId)
            ?? throw new NotFoundException("Presentación no encontrada");

        if (presentacion.PresentacionFecha != null)
            throw new BadRequestException("No existe presentación pendiente");        

        // Create trabajador
        var trabajador = new SvccTrabajador
        {
            PresentacionInterno = presentacion.Interno,
            EmpleadorCuit = presentacion.EmpleadorCuit,
            Cuil = request.Cuil,
            IdEstablecimientoEmpresa = request.IdEstablecimientoEmpresa,     
        };

        await _unitOfWork.Repository<SvccTrabajador>().AddAsync(trabajador, true);

        // Add actividades if provided
        if (request.Actividades?.Count > 0)
        {
            var actividades = request.Actividades
                .Select(a => new SvccActividad
                {
                    TrabajadorInterno = trabajador.Interno,
                    IdActividad = a.IdActividad,                    
                })
                .ToList();

            foreach (var actividad in actividades)
            {
                await _unitOfWork.Repository<SvccActividad>().AddAsync(actividad, true);
            }
        }

        return _mapper.Map<SvccTrabajador, TrabajadorVm>(trabajador);
    }
}

