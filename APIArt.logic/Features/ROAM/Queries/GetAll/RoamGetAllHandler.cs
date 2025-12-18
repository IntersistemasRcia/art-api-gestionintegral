using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.ROAM.Queries.GetAll;

public class RoamGetAllHandler : IRequestHandler<RoamGetAllQuery, IReadOnlyCollection<RoamVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RoamGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyCollection<RoamVm>> Handle(RoamGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await _unitOfWork.Repository<RefRoam>().GetAllAsync();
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
