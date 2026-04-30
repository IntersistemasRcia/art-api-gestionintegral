using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.AvisosObra.Commands.Create;

public class AvisoObraCreateHandler : IRequestHandler<AvisoObraCreateCommand, AvisoObraVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AvisoObraCreateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AvisoObraVm> Handle(AvisoObraCreateCommand request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<AvisoObra>(request);

        await _unitOfWork.Repository<AvisoObra>().AddAsync(entity, true);

        return _mapper.Map<AvisoObraVm>(entity);
    }
}
