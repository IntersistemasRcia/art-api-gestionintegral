using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.Sustancias.Commands.Delete;

public class SustanciaDeleteHandler
    : IRequestHandler<SustanciaDeleteCommand, SustanciaVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SustanciaDeleteHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<SustanciaVm> Handle(
        SustanciaDeleteCommand request, CancellationToken cancellationToken)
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

        var vm = _mapper.Map<SvccSustancium, SustanciaVm>(entity);

        _unitOfWork.Repository<SvccSustancium>().Delete(entity);
        await _unitOfWork.CommitAsync();

        return vm;
    }
}
