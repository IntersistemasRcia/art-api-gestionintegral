using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.Sustancias.Commands.Create;

public class SustanciaCreateHandler
    : IRequestHandler<SustanciaCreateCommand, SustanciaVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SustanciaCreateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<SustanciaVm> Handle(
        SustanciaCreateCommand request, CancellationToken cancellationToken)
    {
        if (request.PresentacionId <= 0)
            throw new BadRequestException("PresentacionId is required");

        // Get presentation
        var presentacion = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.PresentacionId)
            ?? throw new NotFoundException("Presentación no encontrada");

        if (presentacion.PresentacionFecha != null)
            throw new BadRequestException("No existe presentación pendiente");

        // Create substance
        var sustancia = new SvccSustancium
        {
            PresentacionInterno = presentacion.Interno,
            EmpleadorCuit = presentacion.EmpleadorCuit,
            IdEstablecimientoEmpresa = request.IdEstablecimientoEmpresa,
            IdSustancia = request.IdSustancia,
            NombreComercial = request.NombreComercial,
            CantidadAnual = request.CantidadAnual,
            IdUnidadDeMedida = request.IdUnidadDeMedida,
            FechaInsert = DateOnly.FromDateTime(DateTime.Now)
        };

        await _unitOfWork.Repository<SvccSustancium>().AddAsync(sustancia, true);

        return _mapper.Map<SvccSustancium, SustanciaVm>(sustancia);
    }
}
