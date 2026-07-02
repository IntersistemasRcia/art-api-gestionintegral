using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using AutoMapper;
using MediatR;

namespace core.Features.VEmpleadorDDJJ.Queries.GetById;

public class VEmpleadorDDJJGetByIdHandler : IRequestHandler<VEmpleadorDDJJGetByIdQuery, VEmpleadorDDJJVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public VEmpleadorDDJJGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<VEmpleadorDDJJVm> Handle(VEmpleadorDDJJGetByIdQuery request, CancellationToken cancellationToken)
    {
        var reg = await _unitOfWork.Repository<VEmpleadorDdjj>().GetFirstOrDefaultAsync(request.Id);

        if (reg == null)
        {
            throw new NotFoundException("No existe el registro de Cta. Cte. Empleador");
        }

        return _mapper.Map<VEmpleadorDdjj, VEmpleadorDDJJVm>(reg);
    }
}
