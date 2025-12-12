using APIArt.core.Contracts;
using APIArt.core.Helpers;
using APIArt.core.Models;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.ObrasSociales.Queries.GetById;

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
