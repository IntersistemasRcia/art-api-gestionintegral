using AutoMapper;
using core.Contracts;
using core.Helpers;
using core.Models;
using core.Specification;
using core.Vms;
using MediatR;
using System.Linq.Expressions;

namespace core.Features.Sustancias.Queries.GetAll;

public class SustanciasGetAllHandler
    : IRequestHandler<SustanciasGetAllQuery, Pagination<SustanciaVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SustanciasGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Pagination<SustanciaVm>> Handle(
        SustanciasGetAllQuery request, CancellationToken cancellationToken)
    {
        if (request.PresentacionId <= 0)
            throw new ArgumentException("PresentacionId is required");

        var criteria = BuildCriteria(request);

        var list = await _unitOfWork.Repository<SvccSustancium>()
            .GetAllAsync(x => x.PresentacionInterno == request.PresentacionId);

        var count = list.Count;

        var pages = Convert.ToInt32(Math.Ceiling(count / Convert.ToDecimal(request.PageSize)));
        var pagedList = list
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var data = _mapper.Map<IReadOnlyList<SvccSustancium>, IReadOnlyList<SustanciaVm>>(pagedList);

        return new Pagination<SustanciaVm>
        {
            Index = request.PageIndex,
            Size = request.PageSize,
            Count = count,
            Data = data
        };
    }

    private Expression<Func<SvccSustancium, bool>> BuildCriteria(SustanciasGetAllQuery request)
    {
        var criteria = (Expression<Func<SvccSustancium, bool>>)(x => x.PresentacionInterno == request.PresentacionId);

        if (request.IdEstablecimientoEmpresa.HasValue)
            criteria = criteria.And(x => x.IdEstablecimientoEmpresa == request.IdEstablecimientoEmpresa);

        if (request.IdSustancia.HasValue)
            criteria = criteria.And(x => x.IdSustancia == request.IdSustancia);

        if (!string.IsNullOrWhiteSpace(request.NombreComercial))
            criteria = criteria.And(x => x.NombreComercial == request.NombreComercial);

        if (request.CantidadAnual.HasValue)
            criteria = criteria.And(x => x.CantidadAnual == request.CantidadAnual);

        if (request.IdUnidadDeMedida.HasValue)
            criteria = criteria.And(x => x.IdUnidadDeMedida == request.IdUnidadDeMedida);

        return criteria;
    }
}
