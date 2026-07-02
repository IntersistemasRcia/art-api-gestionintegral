using AutoMapper;
using core.Contracts;
using core.Models;
using core.Models.CertificadosCoberturaLog;
using core.Specification;
using core.Vms;
using MediatR;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace core.Features.CertificadosCoberturaLog.Queries.GetAll;

public class CertificadosCoberturaLogGetAllHandler : IRequestHandler<CertificadosCoberturaLogGetAllQuery, Pagination<CertificadoCoberturaLogVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CertificadosCoberturaLogGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Pagination<CertificadoCoberturaLogVm>> Handle(CertificadosCoberturaLogGetAllQuery request, CancellationToken cancellationToken)
    {
        request.PageIndex = Math.Max(1, request.PageIndex);
        var totalRecords = await _unitOfWork.Repository<CertificadoCoberturaLog>().CountAsync(x => (!request.Cuit.HasValue || x.CuitEmpleador == request.Cuit.Value) && x.DeletedAt == null);
        request.PageSize = request.PageSize == 0 ? totalRecords : request.PageSize;

        //IReadOnlyList<CertificadoCoberturaLog> list;
        var spec = new BaseSpecification<CertificadoCoberturaLog>(x => (!request.Cuit.HasValue || x.CuitEmpleador == request.Cuit.Value) && x.DeletedAt == null);
        //Order by
        if (!string.IsNullOrWhiteSpace(request.OrderBy))
        {
            var orderSet = new HashSet<ISpecification<CertificadoCoberturaLog>.OrderDetails>();
            var fields = request.OrderBy.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var field in fields)
            {
                var trimmed = field.Trim();
                bool descending = trimmed.StartsWith("-");
                var property = descending ? trimmed.Substring(1) : trimmed;

                // Mapear el nombre del campo a la expresión correspondiente
                Expression<Func<CertificadoCoberturaLog, object>>? expr = property switch
                {
                    "fechaHora" => x => x.FechaHora,                    
                    _ => x => x.FechaHora,
                };

                if (expr != null)
                {
                    orderSet.Add(new ISpecification<CertificadoCoberturaLog>.OrderDetails
                    {
                        By = expr,
                        Descending = descending
                    });
                }
            }

            if (orderSet.Count > 0)
                spec.Order = orderSet;
        }

        // Implementación de paginación
        spec.Pagination = new ISpecification<CertificadoCoberturaLog>.PaginationDetails
        {
            Skip = (request.PageIndex - 1) * request.PageSize,
            Take = request.PageSize
        };

        var list = await _unitOfWork.Repository<CertificadoCoberturaLog>().GetAllAsync(spec);
        

        var data = _mapper.Map<IReadOnlyCollection<CertificadoCoberturaLogVm>>(list);

        return new Pagination<CertificadoCoberturaLogVm>
        {
            Count = totalRecords,
            Index = request.PageIndex,
            Size = request.PageSize > totalRecords ? totalRecords : request.PageSize,
            Data = data.ToList()
        };
    }
}
