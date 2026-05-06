using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.Presentaciones.Commands.Finalize;

public class PresentacionFinalizeHandler
    : IRequestHandler<PresentacionFinalizeCommand, PresentacionVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PresentacionFinalizeHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PresentacionVm> Handle(
        PresentacionFinalizeCommand request, CancellationToken cancellationToken)
    {
        var presentacion = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id);

        if (presentacion == null)
            throw new NotFoundException("Presentación no encontrada");

        // Update presentation with finalization data
        presentacion.PresentacionFecha = DateOnly.FromDateTime(DateTime.Now);
        if (!string.IsNullOrEmpty(request.Observaciones))
            presentacion.Observaciones = request.Observaciones;

        await _unitOfWork.Repository<SvccPresentacion>().UpdateAsync(presentacion, true);

        return _mapper.Map<SvccPresentacion, PresentacionVm>(presentacion);
    }
}
