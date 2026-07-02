using AutoMapper;
using core.Contracts;
using core.Features.VEmpleadorSiniestros.Queries.GetAll;
using core.Features.VEmpleadorSiniestros.Specs;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.VEmpleadorSiniestros.Queries.GetAll;

public class VEmpleadorSiniestrosGetAllHandler : IRequestHandler<VEmpleadorSiniestrosGetAllQuery, IReadOnlyList<VSiniestrosEmpleadorVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public VEmpleadorSiniestrosGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<VSiniestrosEmpleadorVm>> Handle(VEmpleadorSiniestrosGetAllQuery request, CancellationToken cancellationToken)
    {
        var spec = new VEmpleadorSiniestrosSpec(request.CUIT);
        var records = await _unitOfWork.Repository<VSiniestrosEmpleador>().GetAllAsync(spec);

        if (records == null || records.Count == 0)
        {
            return new List<VSiniestrosEmpleadorVm>();
        }

        return _mapper.Map<IReadOnlyList<VSiniestrosEmpleador>, IReadOnlyList<VSiniestrosEmpleadorVm>>(records);
    }
}
