using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using AutoMapper;
using MediatR;

namespace core.Features.Establecimientos.Commands.Update;

public class EstablecimientosUpdateCommandHandler
    : IRequestHandler<EstablecimientosUpdateCommand, EstablecimientoVm>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public EstablecimientosUpdateCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<EstablecimientoVm> Handle(EstablecimientosUpdateCommand request, CancellationToken ct)
    {
        var repo = _uow.Repository<RefEstablecimiento>();

        var entity = await repo.GetFirstOrDefaultAsync(request.Interno);
        if (entity is null)
            throw new NotFoundException($"No existe Establecimiento Interno={request.Interno}");

        _mapper.Map(request.Dto, entity);

        await repo.UpdateAsync(entity);        
        await _uow.CommitAsync();

        return _mapper.Map<EstablecimientoVm>(entity);
    }
}
