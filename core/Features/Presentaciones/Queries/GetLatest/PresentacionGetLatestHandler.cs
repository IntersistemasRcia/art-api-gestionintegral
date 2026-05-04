using AutoMapper;
using core.Contracts;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.Presentaciones.Queries.GetLatest;

public class PresentacionGetLatestHandler
    : IRequestHandler<PresentacionGetLatestQuery, PresentacionVm?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PresentacionGetLatestHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PresentacionVm?> Handle(
        PresentacionGetLatestQuery request, CancellationToken cancellationToken)
    {
        if (request.EmpleadorCuit <= 0)
            throw new ArgumentException("EmpleadorCuit is required");

        var entity = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.EmpleadorCuit == request.EmpleadorCuit);

        if (entity == null)
            return null;

        return _mapper.Map<SvccPresentacion, PresentacionVm>(entity);
    }
}
