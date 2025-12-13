using APIArt.core.Contracts;
using APIArt.core.Helpers;
using APIArt.core.Models;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.ObrasSociales.Queries.GetAll;

public class ObrasSocialesGetAllHandler : IRequestHandler<ObrasSocialesGetAllQuery, IReadOnlyCollection<ObraSocialVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ObrasSocialesGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyCollection<ObraSocialVm>> Handle(ObrasSocialesGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await _unitOfWork.Repository<RefObraSocial>().GetAllAsync();

        foreach (var item in list)
        {
            item.TrimAllStrings();
        }

        return _mapper.Map<IReadOnlyCollection<ObraSocialVm>>(list.OrderBy(x => x.Denominacion));
    }
}
