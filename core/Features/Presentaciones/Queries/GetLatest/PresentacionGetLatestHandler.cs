using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.Presentaciones.Specs;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.Presentaciones.Queries.GetLatest;

public class PresentacionGetLatestHandler
    : IRequestHandler<PresentacionGetLatestQuery, Pagination<PresentacionVm>>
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

    private string[] rolesAdmin = new[] { "Administrador", "AdministradorArt" };

    public async Task<Pagination<PresentacionVm>> Handle(PresentacionGetLatestQuery request, CancellationToken cancellationToken)
    {
        request.Rol = _usuarioService.GetRolName();
        if (!rolesAdmin.Contains(request.Rol))
        {
            if (request.EmpleadorCuit == null || request.EmpleadorCuit.Count == 0)
            {
                throw new BadRequestException("El campo EmpleadorCuit es requerido para usuarios no administradores.");
            }
        }

        var totalRecords = await _unitOfWork.Repository<SvccPresentacion>().CountAsync(x => (rolesAdmin.Contains(request.Rol) && (request.EmpleadorCuit == null || !request.EmpleadorCuit.Any())) || request.EmpleadorCuit.Contains(x.EmpleadorCuit.Value));
        var list = await _unitOfWork.Repository<SvccPresentacion>().GetAllAsync(new PresentacionesSpecs(request));

        var data = _mapper.Map<List<PresentacionVm>>(list);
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
            Count = totalRecords,
            Index = request.PageIndex,
            Size = request.PageSize > totalRecords ? totalRecords : request.PageSize,
            Data = data
        };
    }
}
