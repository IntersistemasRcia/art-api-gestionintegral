using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Helpers;
using core.Models;
using core.Specification;
using core.Vms;
using MediatR;
using System.Linq.Expressions;

namespace core.Features.EstablecimientosDeclarados.Queries.GetAll;

public class EstablecimientosDeclaradosGetAllHandler
    : IRequestHandler<EstablecimientosDeclaradosGetAllQuery, Pagination<EstablecimientoDeclaradoVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EstablecimientosDeclaradosGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Pagination<EstablecimientoDeclaradoVm>> Handle(
        EstablecimientosDeclaradosGetAllQuery request, CancellationToken cancellationToken)
    {
        var presentacion = await ResolvePresentacionAsync(request);

        if (presentacion == null)
            throw new NotFoundException("No existe presentación");

        var presentacionId = presentacion.Interno;

        Expression<Func<SvccEstablecimientoDeclarado, bool>> criteria =
            x => x.PresentacionInterno == presentacionId;

        if (request.IdEstablecimientoEmpresa.HasValue)
            criteria = criteria.And(x => x.IdEstablecimientoEmpresa == request.IdEstablecimientoEmpresa.Value);

        if (!string.IsNullOrWhiteSpace(request.DescripcionActividad))
            criteria = criteria.And(x => x.DescripcionActividad == request.DescripcionActividad);

        if (request.CantTrabEventualesProd.HasValue)
            criteria = criteria.And(x => x.CantTrabEventualesProd == request.CantTrabEventualesProd.Value);

        if (request.CantTrabEventualesAdmin.HasValue)
            criteria = criteria.And(x => x.CantTrabEventualesAdmin == request.CantTrabEventualesAdmin.Value);

        if (request.CantTrabPropiosProd.HasValue)
            criteria = criteria.And(x => x.CantTrabPropiosProd == request.CantTrabPropiosProd.Value);

        if (request.CantTrabPropiosAdmin.HasValue)
            criteria = criteria.And(x => x.CantTrabPropiosAdmin == request.CantTrabPropiosAdmin.Value);

        if (!string.IsNullOrWhiteSpace(request.Mail))
            criteria = criteria.And(x => x.Mail == request.Mail);

        if (!string.IsNullOrWhiteSpace(request.Telefono))
            criteria = criteria.And(x => x.Telefono == request.Telefono);

        if (request.CuilContacto.HasValue)
            criteria = criteria.And(x => x.CuilContacto == request.CuilContacto.Value);

        if (request.PermitidoFumar.HasValue)
            criteria = criteria.And(x => x.PermitidoFumar == request.PermitidoFumar.Value);

        if (request.LugaresCerradosParaFumar.HasValue)
            criteria = criteria.And(x => x.LugaresCerradosParaFumar == request.LugaresCerradosParaFumar.Value);

        var specification = new BaseSpecification<SvccEstablecimientoDeclarado>(criteria)
        {
            Order = BuildOrderDetails(request.Order),
            Pagination = new()
            {
                Skip = (request.PageIndex - 1) * request.PageSize,
                Take = request.PageSize
            }
        };

        var list = await _unitOfWork.Repository<SvccEstablecimientoDeclarado>().GetAllAsync(specification);

        specification.Pagination = null;
        var count = await _unitOfWork.Repository<SvccEstablecimientoDeclarado>().CountAsync(criteria);

        var pageSize = request.PageSize == 0 ? count : request.PageSize;

        return new Pagination<EstablecimientoDeclaradoVm>
        {
            Index = pageSize == 0 ? 1 : request.PageIndex,
            Size = pageSize,
            Count = count,
            Data = _mapper.Map<IReadOnlyList<EstablecimientoDeclaradoVm>>(list)
        };
    }

    private async Task<SvccPresentacion?> ResolvePresentacionAsync(EstablecimientosDeclaradosGetAllQuery request)
    {
        if (request.PresentacionId.HasValue)
        {
            return await _unitOfWork.Repository<SvccPresentacion>()
                .GetFirstOrDefaultAsync(x => x.Interno == request.PresentacionId.Value);
        }

        if (request.Cuit <= 0)
            return null;

        var spec = new BaseSpecification<SvccPresentacion>(x => x.EmpleadorCuit == request.Cuit)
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

    private HashSet<ISpecification<SvccEstablecimientoDeclarado>.OrderDetails> BuildOrderDetails(string? orderStr)
    {
        var orderDetails = new HashSet<ISpecification<SvccEstablecimientoDeclarado>.OrderDetails>
        {
            new() { By = x => x.Interno, Descending = true }
        };

        if (string.IsNullOrWhiteSpace(orderStr))
            return orderDetails;

        var descending = orderStr.StartsWith('-');
        var fieldName = orderStr.TrimStart(['+', '-']).ToUpper();

        var detail = new ISpecification<SvccEstablecimientoDeclarado>.OrderDetails { Descending = descending };

        detail.By = fieldName switch
        {
            "INTERNO" => x => x.Interno,
            "IDESTABLECIMIENTOEMPRESA" => x => x.IdEstablecimientoEmpresa,
            "DESCRIPCIONACTIVIDAD" => x => x.DescripcionActividad,
            "CANTTRABEVENTUALESPROD" => x => x.CantTrabEventualesProd,
            "CANTTRABEVENTUALESADMIN" => x => x.CantTrabEventualesAdmin,
            "CANTTRABPROPIOSPROD" => x => x.CantTrabPropiosProd,
            "CANTTRABPROPIOSADMIN" => x => x.CantTrabPropiosAdmin,
            "MAIL" => x => x.Mail,
            "TELEFONO" => x => x.Telefono,
            "CUILCONTACTO" => x => x.CuilContacto,
            "PERMITIDOFUMAR" => x => x.PermitidoFumar,
            "LUGARESCERRADOSPARAFUMAR" => x => x.LugaresCerradosParaFumar,
            _ => x => x.Interno
        };

        return new HashSet<ISpecification<SvccEstablecimientoDeclarado>.OrderDetails> { detail };
    }
}
