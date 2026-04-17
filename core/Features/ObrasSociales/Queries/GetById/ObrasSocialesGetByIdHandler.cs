using core.Contracts;
using core.Helpers;
using core.Models;
using core.Vms;
using AutoMapper;
using MediatR;

namespace core.Features.ObrasSociales.Queries.GetById;

public class ObrasSocialesGetByIdHandler : IRequestHandler<ObrasSocialesGetByIdQuery, ObraSocialVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ObrasSocialesGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ObraSocialVm> Handle(ObrasSocialesGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await _unitOfWork.Repository<RefObraSocial>().GetFirstOrDefaultAsync(request.Id);

        if (record != null)
        {
            record.TrimAllStrings();
        }

        return _mapper.Map<ObraSocialVm>(record);
    }
}
