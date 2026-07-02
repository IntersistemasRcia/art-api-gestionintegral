using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Helpers;
using core.Models;
using core.Models.ARTAuth;
using core.Specification;
using core.Vms;
using Dapper;
using MediatR;
using System.Linq.Expressions;

namespace core.Features.AvisosObra.Queries.GetUltimos;

public class AvisosObraGetUltimosHandler : IRequestHandler<AvisosObraGetUltimosQuery, IReadOnlyList<AvisoObraVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IUsuarioService _usuarioService;

    private string[] rolesAdmin = new[] { "Administrador", "AdministradorArt" };
    public AvisosObraGetUltimosHandler(IUnitOfWork unitOfWork, IMapper mapper, IUsuarioService usuarioService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _usuarioService = usuarioService;
    }

    public async Task<IReadOnlyList<AvisoObraVm>> Handle(AvisosObraGetUltimosQuery request, CancellationToken cancellationToken)
    {
        Expression<Func<VAvisoObraUltimo, bool>>? criteria = null;
        var cuits = request.Cuits ?? [];
        if (cuits.Length == 0)
        {
            var role = _usuarioService.GetRolName();
            if (!rolesAdmin.Contains(role))
            {
                throw new BadRequestException("El campo Cuits es requerido para usuarios no administradores.");
            }
        }
        else
        {
            criteria = x => cuits.Contains(x.EmpleadorCuit);
        }

        if (request.ObraNumero.HasValue && request.ObraNumero.Value > 0)
        {
            var obraNumero = request.ObraNumero.Value;
            criteria = criteria == null 
                ? x => x.ObraNumero == obraNumero 
                : criteria.And(x => x.ObraNumero == obraNumero);
        }

        if (request.ObraSecuencia.HasValue && request.ObraSecuencia.Value > 0)
        {
            var obraSecuencia = request.ObraSecuencia.Value;
            criteria = criteria == null 
                ? x => x.ObraSecuencia == obraSecuencia 
                : criteria.And(x => x.ObraSecuencia == obraSecuencia);
        }

        var specification = criteria == null 
            ? new BaseSpecification<VAvisoObraUltimo>() 
            : new BaseSpecification<VAvisoObraUltimo>(criteria);

        specification.Pagination = new()
        {
            Skip = (request.PageIndex - 1) * request.PageSize,
            Take = request.PageSize
        };

        var list = await _unitOfWork.Repository<VAvisoObraUltimo>().GetAllAsync(specification);

        return _mapper.Map<IReadOnlyList<AvisoObraVm>>(list);
    }
}
