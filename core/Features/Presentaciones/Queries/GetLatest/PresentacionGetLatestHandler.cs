using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Models.ARTAuth;
using core.Vms;
using Dapper;
using MediatR;

namespace core.Features.Presentaciones.Queries.GetLatest;

public class PresentacionGetLatestHandler
    : IRequestHandler<PresentacionGetLatestQuery, IReadOnlyList<PresentacionVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IUsuarioService _usuarioService;

    public PresentacionGetLatestHandler(IUnitOfWork unitOfWork, IMapper mapper, IUsuarioService usuarioService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _usuarioService = usuarioService;
    }

    public async Task<IReadOnlyList<PresentacionVm>> Handle(
        PresentacionGetLatestQuery request, CancellationToken cancellationToken)
    {
        if (request.EmpleadorCuit == null || request.EmpleadorCuit.Count == 0)
        {
            var role = _usuarioService.GetRolName();
            if (role != "Administrador")
            {
                throw new BadRequestException("El campo EmpleadorCuit es requerido para usuarios no administradores.");
            }
        }        

        var entity = request.EmpleadorCuit == null || request.EmpleadorCuit.Count == 0 
            ? await _unitOfWork.Repository<SvccPresentacion>().GetAllAsync()
            : await _unitOfWork.Repository<SvccPresentacion>().GetAllAsync(x => request.EmpleadorCuit.Contains(x.EmpleadorCuit.Value));

        if (entity == null)
            return null;

        return _mapper.Map<IReadOnlyList<SvccPresentacion>, IReadOnlyList<PresentacionVm>>(entity);
    }
}
