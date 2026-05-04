using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Helpers;
using core.Models;
using core.Specification;
using core.Vms;
using MediatR;
using System.Linq.Expressions;

namespace core.Features.EmpresasTercerizadas.Queries.GetAll;

public class EmpresasTercerizadasGetAllHandler
    : IRequestHandler<EmpresasTercerizadasGetAllQuery, Pagination<EmpresaTercerizadaVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EmpresasTercerizadasGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Pagination<EmpresaTercerizadaVm>> Handle(
        EmpresasTercerizadasGetAllQuery request, CancellationToken cancellationToken)
    {
        var presentacion = await ResolvePresentacionAsync(request);

        if (presentacion == null)
            throw new NotFoundException("No existe presentación");

        var presentacionId = presentacion.Interno;

        Expression<Func<SvccEmpresaTercerizadum, bool>> criteria =
            x => x.PresentacionInterno == presentacionId;

        if (request.CIIU.HasValue)
        {
            var ciiu = request.CIIU.Value;
            criteria = criteria.And(x => x.Ciiu == ciiu);
        }

        if (request.CantidadTrabajadores.HasValue)
        {
            var cantidad = request.CantidadTrabajadores.Value;
            criteria = criteria.And(x => x.CantidadTrabajadores == cantidad);
        }

        var specification = new BaseSpecification<SvccEmpresaTercerizadum>(criteria)
        {
            Order = new HashSet<ISpecification<SvccEmpresaTercerizadum>.OrderDetails>
            {
                new() { By = x => x.Interno, Descending = true }
            }
        };

        var skip = request.Skip ?? 0;
        var take = request.Take ?? 1000;

        specification.Pagination = new() { Skip = skip, Take = take };

        var list = await _unitOfWork.Repository<SvccEmpresaTercerizadum>().GetAllAsync(specification);

        specification.Pagination = null;
        var count = await _unitOfWork.Repository<SvccEmpresaTercerizadum>().CountAsync(criteria);

        var pageSize = take == 0 ? count : take;

        return new Pagination<EmpresaTercerizadaVm>
        {
            Index = pageSize == 0 ? 1 : (skip / pageSize) + 1,
            Size = pageSize,
            Count = count,
            Data = _mapper.Map<IReadOnlyList<EmpresaTercerizadaVm>>(list)
        };
    }

    private async Task<SvccPresentacion?> ResolvePresentacionAsync(EmpresasTercerizadasGetAllQuery request)
    {
        if (request.PresentacionId.HasValue)
        {
            var byId = request.PresentacionId.Value;
            return await _unitOfWork.Repository<SvccPresentacion>()
                .GetFirstOrDefaultAsync(x => x.Interno == byId);
        }

        if (request.Cuit <= 0)
            return null;

        var cuit = request.Cuit;
        var spec = new BaseSpecification<SvccPresentacion>(x => x.EmpleadorCuit == cuit)
        {
            Order = new HashSet<ISpecification<SvccPresentacion>.OrderDetails>
            {
                new() { By = x => x.Interno, Descending = true }
            },
            Pagination = new() { Skip = 0, Take = 1 }
        };

        var list = await _unitOfWork.Repository<SvccPresentacion>().GetAllAsync(spec);
        return list.FirstOrDefault();
    }
}
