using AutoMapper;
using core.Contracts;
using core.Models;
using core.Specification;
using core.Vms;
using MediatR;

namespace core.Features.EstablecimientosDeclarados.Queries.GetById;

public class EstablecimientoDeclaradoGetByIdHandler
    : IRequestHandler<EstablecimientoDeclaradoGetByIdQuery, EstablecimientoDeclaradoVm?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EstablecimientoDeclaradoGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<EstablecimientoDeclaradoVm?> Handle(
        EstablecimientoDeclaradoGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await _unitOfWork.Repository<SvccEstablecimientoDeclarado>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id);

        if (record == null)
            return null;

        return _mapper.Map<EstablecimientoDeclaradoVm>(record);
    }
}
