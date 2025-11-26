using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.ROAM.Queries;

public class RoamGetByDetalleHandler : IRequestHandler<RoamGetByDetalleQuery, IReadOnlyCollection<RoamVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RoamGetByDetalleHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyCollection<RoamVm>> Handle(RoamGetByDetalleQuery request, CancellationToken cancellationToken)
    {
        var list = await _unitOfWork.Repository<RefRoam>().GetAllAsync(x => x.ROAMDetalle.Contains(request.Detalle));
        if (list is null || !list.Any())
        {
            return Array.Empty<RoamVm>();
        }

        foreach (var item in list)
        {
            item.ROAMDetalle = item.ROAMDetalle?.Trim();
        }

        return _mapper.Map<IReadOnlyCollection<RoamVm>>(list.OrderBy(x => x.ROAMDetalle));
    }
}
