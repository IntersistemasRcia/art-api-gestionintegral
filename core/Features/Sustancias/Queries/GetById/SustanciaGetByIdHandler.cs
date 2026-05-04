using AutoMapper;
using core.Contracts;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.Sustancias.Queries.GetById;

public class SustanciaGetByIdHandler
    : IRequestHandler<SustanciaGetByIdQuery, SustanciaVm?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SustanciaGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<SustanciaVm?> Handle(
        SustanciaGetByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<SvccSustancium>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id);

        if (entity == null)
            return null;

        return _mapper.Map<SvccSustancium, SustanciaVm>(entity);
    }
}
