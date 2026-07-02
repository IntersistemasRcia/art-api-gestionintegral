using core.Contracts;
using core.Exceptions;
using core.Helpers;
using core.Models;
using core.Specification;
using core.Vms;
using core.Features.Establecimientos.Queries.GetByEmpresa;
using AutoMapper;
using MediatR;

namespace core.Features.Establecimientos.Queries.GetAll;

public class EstablecimientosGetByEmpresaHandler : IRequestHandler<EstablecimientosGetByEmpresaQuery, IReadOnlyList<EstablecimientoVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EstablecimientosGetByEmpresaHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<EstablecimientoVm>> Handle(EstablecimientosGetByEmpresaQuery request, CancellationToken cancellationToken)
    {
        var spec = new BaseSpecification<RefEstablecimiento>(x => x.CUIT == request.CUIT);
        if (request.Activos is bool activos)
        {
            spec.Criteria = activos
                ? spec.Criteria.And(r => r.BajaMotivo == null || r.BajaMotivo == 0)
                : spec.Criteria.And(r => r.BajaMotivo != null && r.BajaMotivo != 0);
        }

        var list = await _unitOfWork.Repository<RefEstablecimiento>().GetAllAsync(spec);
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron Establecimientos");

        return _mapper.Map<List<EstablecimientoVm>>(list);
    }
}
