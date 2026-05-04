using AutoMapper;
using core.Contracts;
using core.Helpers;
using core.Models;
using core.Specification;
using core.Vms;
using MediatR;
using System.Linq.Expressions;

namespace core.Features.AvisosObra.Queries.GetUltimos;

public class AvisosObraGetUltimosHandler : IRequestHandler<AvisosObraGetUltimosQuery, IReadOnlyList<AvisoObraVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AvisosObraGetUltimosHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<AvisoObraVm>> Handle(AvisosObraGetUltimosQuery request, CancellationToken cancellationToken)
    {
        var cuits = request.Cuits ?? [];
        Expression<Func<VAvisoObraUltimo, bool>> criteria = x => cuits.Contains(x.EmpleadorCuit);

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

        var specification = new BaseSpecification<VAvisoObraUltimo>(criteria);
        
            specification.Pagination = new()
            {
                Skip = (request.PageIndex - 1) * request.PageSize,
                Take = request.PageSize
            };

        var list = await _unitOfWork.Repository<VAvisoObraUltimo>().GetAllAsync(specification);

        return _mapper.Map<IReadOnlyList<AvisoObraVm>>(list);
    }
}
