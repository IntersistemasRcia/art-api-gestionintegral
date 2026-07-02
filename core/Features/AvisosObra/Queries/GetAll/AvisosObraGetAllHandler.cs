using AutoMapper;
using core.Contracts;
using core.Helpers;
using core.Models;
using core.Specification;
using core.Vms;
using MediatR;
using System.Linq.Expressions;

namespace core.Features.AvisosObra.Queries.GetAll;

public class AvisosObraGetAllHandler : IRequestHandler<AvisosObraGetAllQuery, IReadOnlyList<AvisoObraVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AvisosObraGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<AvisoObraVm>> Handle(AvisosObraGetAllQuery request, CancellationToken cancellationToken)
    {
        Expression<Func<AvisoObra, bool>> criteria = x => x.EmpleadorCuit == request.Cuit;

        if (request.ObraNumero.HasValue)
        {
            var obraNumero = request.ObraNumero.Value;
            criteria = criteria.And(x => x.ObraNumero == obraNumero);
        }

        if (request.ObraSecuencia.HasValue)
        {
            var obraSecuencia = request.ObraSecuencia.Value;
            criteria = criteria.And(x => x.ObraSecuencia == obraSecuencia);
        }

        var specification = new BaseSpecification<AvisoObra>(criteria);

        if (request.Skip.HasValue || request.Take.HasValue)
        {
            specification.Pagination = new()
            {
                Skip = request.Skip ?? 0,
                Take = request.Take ?? 100
            };
        }

        specification.Order = new HashSet<ISpecification<AvisoObra>.OrderDetails>
        {
            new() { By = x => x.Interno, Descending = true }
        };

        var list = await _unitOfWork.Repository<AvisoObra>().GetAllAsync(specification);

        return _mapper.Map<IReadOnlyList<AvisoObraVm>>(list);
    }
}
