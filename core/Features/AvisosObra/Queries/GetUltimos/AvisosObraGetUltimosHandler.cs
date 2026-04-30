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
        Expression<Func<VAvisoObraUltimo, bool>> criteria = x => x.EmpleadorCuit == request.Cuit;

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

        if (request.Skip.HasValue || request.Take.HasValue)
        {
            specification.Pagination = new()
            {
                Skip = request.Skip ?? 0,
                Take = request.Take ?? 100
            };
        }

        var list = await _unitOfWork.Repository<VAvisoObraUltimo>().GetAllAsync(specification);

        return _mapper.Map<IReadOnlyList<AvisoObraVm>>(list);
    }
}
