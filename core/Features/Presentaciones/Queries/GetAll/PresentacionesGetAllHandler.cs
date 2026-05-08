using AutoMapper;
using core.Contracts;
using core.Models;
using core.Specification;
using core.Vms;
using MediatR;
using System.Linq.Expressions;

namespace core.Features.Presentaciones.Queries.GetAll;

public class PresentacionesGetAllHandler
    : IRequestHandler<PresentacionesGetAllQuery, Pagination<PresentacionVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PresentacionesGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Pagination<PresentacionVm>> Handle(
        PresentacionesGetAllQuery request, CancellationToken cancellationToken)
    {
        if (request.EmpleadorCuit == null || request.EmpleadorCuit.Count == 0)
            throw new ArgumentException("EmpleadorCuit is required");

        var criteria = BuildCriteria(request);
        var spec = new BaseSpecification<SvccPresentacion>(criteria)
        {
            Order = BuildOrderDetails(request.Order),
            Pagination = new() { Skip = (request.PageIndex - 1) * request.PageSize, Take = request.PageSize }
        };

        var list = await _unitOfWork.Repository<SvccPresentacion>().GetAllAsync(spec);
        var count = await _unitOfWork.Repository<SvccPresentacion>().CountAsync(criteria);

        var pages = Convert.ToInt32(Math.Ceiling(count / Convert.ToDecimal(request.PageSize)));
        var data = _mapper.Map<IReadOnlyList<SvccPresentacion>, IReadOnlyList<PresentacionVm>>(list);

        foreach (var vm in data)
        {
            var referenteDatos = await _unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == vm.EmpleadorCuit);
            if (referenteDatos != null)
            {
                vm.EmpleadorRazonSocial = referenteDatos.RazonSocial;
            }
        }

        return new Pagination<PresentacionVm>
        {
            Index = request.PageIndex,
            Size = request.PageSize,
            Count = count,
            Data = data
        };
    }

    private Expression<Func<SvccPresentacion, bool>> BuildCriteria(PresentacionesGetAllQuery request)
    {
        return x => request.EmpleadorCuit.Contains(x.EmpleadorCuit);
    }

    private HashSet<ISpecification<SvccPresentacion>.OrderDetails> BuildOrderDetails(string? order)
    {
        var orderDetails = new HashSet<ISpecification<SvccPresentacion>.OrderDetails>();

        if (string.IsNullOrWhiteSpace(order))
        {
            orderDetails.Add(new() { By = r => r.Interno, Descending = true });
            return orderDetails;
        }

        var descending = order.StartsWith('-');
        var field = order.TrimStart('+', '-').ToUpperInvariant();

        switch (field)
        {
            case "INTERNO":
                orderDetails.Add(new() { By = r => r.Interno, Descending = descending });
                break;
            case "EMPLEADORCUIT":
                orderDetails.Add(new() { By = r => r.EmpleadorCuit, Descending = descending });
                break;
            case "PRESENTACIONFECHA":
                orderDetails.Add(new() { By = r => r.PresentacionFecha, Descending = descending });
                break;
            default:
                orderDetails.Add(new() { By = r => r.Interno, Descending = true });
                break;
        }

        return orderDetails;
    }
}
