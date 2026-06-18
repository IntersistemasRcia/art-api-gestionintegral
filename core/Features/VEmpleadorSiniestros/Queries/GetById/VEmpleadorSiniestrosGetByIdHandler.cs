using AutoMapper;
using core.Contracts;
using core.Features.VEmpleadorSiniestros.Queries.GetById;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.VEmpleadorSiniestros.Queries.GetById;

public class VEmpleadorSiniestrosGetByIdHandler : IRequestHandler<VEmpleadorSiniestrosGetByIdQuery, VSiniestrosEmpleadorVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public VEmpleadorSiniestrosGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<VSiniestrosEmpleadorVm> Handle(VEmpleadorSiniestrosGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await _unitOfWork.Repository<VSiniestrosEmpleador>().GetFirstOrDefaultAsync(request.Id);

        if (record == null)
        {
            throw new KeyNotFoundException($"No existe la póliza con ID {request.Id}");
        }

        return _mapper.Map<VSiniestrosEmpleador, VSiniestrosEmpleadorVm>(record);
    }
}
