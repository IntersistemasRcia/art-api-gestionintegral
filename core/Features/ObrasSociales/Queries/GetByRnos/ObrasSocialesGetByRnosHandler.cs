using core.Contracts;
using core.Helpers;
using core.Models;
using core.Vms;
using AutoMapper;
using MediatR;

namespace core.Features.ObrasSociales.Queries.GetByRnos;

public class ObrasSocialesGetByRnosHandler : IRequestHandler<ObrasSocialesGetByRnosQuery, ObraSocialVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ObrasSocialesGetByRnosHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ObraSocialVm> Handle(ObrasSocialesGetByRnosQuery request, CancellationToken cancellationToken)
    {
        var record = await _unitOfWork.Repository<RefObraSocial>().GetFirstOrDefaultAsync(x => x.Rnos == request.Rnos);

        if (record != null)
        {
            record.TrimAllStrings();
        }

        return _mapper.Map<ObraSocialVm>(record);
    }
}
