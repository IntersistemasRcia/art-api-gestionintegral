using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.AvisosObra.Commands.Delete;

public class AvisoObraDeleteHandler : IRequestHandler<AvisoObraDeleteCommand, AvisoObraVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AvisoObraDeleteHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AvisoObraVm> Handle(AvisoObraDeleteCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<AvisoObra>().GetFirstOrDefaultAsync(request.Id);
        if (entity == null)
            throw new NotFoundException($"No se encuentra el aviso de obra {request.Id}");

        if (entity.ConfirmacionFecha != null)
            throw new BadRequestException(
                $"El aviso de obra {request.Id} ya fue confirmado el {entity.ConfirmacionFecha} y no se puede borrar.");

        var vm = _mapper.Map<AvisoObraVm>(entity);

        _unitOfWork.Repository<AvisoObra>().Delete(entity);
        await _unitOfWork.CommitAsync();

        return vm;
    }
}
