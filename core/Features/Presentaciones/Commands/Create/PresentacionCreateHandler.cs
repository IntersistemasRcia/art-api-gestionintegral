using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Specification;
using core.Vms;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;

namespace core.Features.Presentaciones.Commands.Create;

public class PresentacionCreateHandler
    : IRequestHandler<PresentacionCreateCommand, PresentacionVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PresentacionCreateHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PresentacionVm> Handle(
        PresentacionCreateCommand request, CancellationToken cancellationToken)
    {
        if (request.EmpleadorCuit <= 0)
            throw new BadRequestException("EmpleadorCuit is required");

        // Check if there's a pending presentation
        var latestPresentacion = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.EmpleadorCuit == request.EmpleadorCuit);

        if (latestPresentacion != null && latestPresentacion.PresentacionFecha == null)
            throw new BadRequestException("Existe presentación pendiente");

        // Create new presentation with default IdProgramaMuestra
        var nueva = new SvccPresentacion
        {
            EmpleadorCuit = request.EmpleadorCuit,
            IdPresentacion = request.IdPresentacion,
            NumeroDePoliza = request.NumeroDePoliza,
            IdMotivo = request.IdMotivo,
            Version = request.Version,
            Observaciones = request.Observaciones,
            IdProgramaMuestra = 51,
        };

        await _unitOfWork.Repository<SvccPresentacion>().AddAsync(nueva, true);

        return _mapper.Map<SvccPresentacion, PresentacionVm>(nueva);
    }


}
