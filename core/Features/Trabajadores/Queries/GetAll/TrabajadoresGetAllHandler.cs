using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;
using System.Linq.Expressions;

namespace core.Features.Trabajadores.Queries.GetAll;

public class TrabajadoresGetAllHandler
    : IRequestHandler<TrabajadoresGetAllQuery, Pagination<TrabajadorVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TrabajadoresGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Pagination<TrabajadorVm>> Handle(
        TrabajadoresGetAllQuery request, CancellationToken cancellationToken)
    {
        // Resolve presentation
        SvccPresentacion? pre = null;

        if (request.PresentacionId.HasValue && request.PresentacionId > 0)
        {
            pre = await _unitOfWork.Repository<SvccPresentacion>()
                .GetFirstOrDefaultAsync(x => x.Interno == request.PresentacionId);
        }

        if (pre == null)
            throw new BadRequestException("No existe presentación");

        if (pre.PresentacionFecha != null)
            throw new BadRequestException("La presentación no está en estado pendiente");

        // Build criteria
        var allTrabajadores = await _unitOfWork.Repository<SvccTrabajador>()
            .GetAllAsync(x => x.PresentacionInterno == pre.Interno);

        // Apply filters
        if (request.Cuil.HasValue)
            allTrabajadores = allTrabajadores.Where(x => x.Cuil == request.Cuil).ToList();

        if (request.IdEstablecimientoEmpresa.HasValue)
            allTrabajadores = allTrabajadores.Where(x => x.IdEstablecimientoEmpresa == request.IdEstablecimientoEmpresa).ToList();

        var count = allTrabajadores.Count;

        // Apply pagination
        var pagedList = allTrabajadores
            .OrderByDescending(x => x.Interno)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var data = _mapper.Map<IReadOnlyList<SvccTrabajador>, IReadOnlyList<TrabajadorVm>>(pagedList);

        return new Pagination<TrabajadorVm>
        {
            Index = request.PageIndex,
            Size = request.PageSize,
            Count = count,
            Data = data
        };
    }
}

