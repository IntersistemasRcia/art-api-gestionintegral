using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using APIArt.core.Vms;
using APIArt.logic.Features.Establecimientos.Queries.GetByEmpresa;
using AutoMapper;
using MediatR;

namespace APIArt.core.Features.Establecimientos.Queries.GetAll;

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
        var list = await _unitOfWork.Repository<RefEstablecimiento>().GetAllAsync(x => x.CUIT == request.CUIT && x.FechaBaja == null);
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron Establecimientos");

        return _mapper.Map<List<EstablecimientoVm>>(list);
    }
}
