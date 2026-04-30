using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.AvisosObra.Commands.Update;

public class AvisoObraUpdateHandler : IRequestHandler<AvisoObraUpdateCommand, AvisoObraVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AvisoObraUpdateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AvisoObraVm> Handle(AvisoObraUpdateCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<AvisoObra>().GetFirstOrDefaultAsync(request.Interno);
        if (entity == null)
            throw new NotFoundException($"No se encuentra el aviso de obra {request.Interno}");

        if (entity.ConfirmacionFecha != null)
            throw new BadRequestException(
                $"El aviso de obra {request.Interno} ya fue confirmado el {entity.ConfirmacionFecha} y no se puede modificar, " +
                $"debe agregar una nueva con numero {entity.ObraNumero} a modo correctivo.");

        _mapper.Map(request, entity);

        await _unitOfWork.Repository<AvisoObra>().UpdateAsync(entity, true);

        return _mapper.Map<AvisoObraVm>(entity);
    }
}
