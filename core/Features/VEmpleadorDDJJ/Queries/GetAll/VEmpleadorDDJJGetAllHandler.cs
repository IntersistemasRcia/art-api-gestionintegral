using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.VEmpleadorDDJJ.Specs;
using core.Models;
using core.Models.FormulariosRGRL;
using core.Vms;
using MediatR;
using System.Linq.Expressions;

namespace core.Features.VEmpleadorDDJJ.Queries.GetAll;

public class VEmpleadorDDJJGetAllHandler : IRequestHandler<VEmpleadorDDJJGetAllQuery, Pagination<VEmpleadorDDJJVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IUsuarioService _usuarioService;

    public VEmpleadorDDJJGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper, IUsuarioService usuarioService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _usuarioService = usuarioService;
    }

    private string[] rolesAdmin = new[] { "Administrador", "AdministradorArt" };

    public async Task<Pagination<VEmpleadorDDJJVm>> Handle(VEmpleadorDDJJGetAllQuery request, CancellationToken cancellationToken)
    {
        var rolName = _usuarioService.GetRolName();
        request.RolName = rolName;

        if (!rolesAdmin.Contains(rolName))
        {
            if (request.CUIT == null || !request.CUIT.Any())
            {
                throw new BadRequestException("Debe especificar los CUIT para filtrar por el Rol del usuario");
            }
        }

        Expression<Func<VEmpleadorDdjj, bool>> filter = x =>
            (rolesAdmin.Contains(request.RolName) && (request.CUIT == null || !request.CUIT.Any())) || request.CUIT.Contains((long)x.Cuit);
        var count = await _unitOfWork.Repository<VEmpleadorDdjj>().CountAsync(filter);

        var list = await _unitOfWork.Repository<VEmpleadorDdjj>().GetAllAsync(new VEmpleadorDDJJSpec(request) { Criteria = filter });

        var pagesize = Convert.ToDecimal(request.PageSize);
        if (pagesize == 0 || pagesize == null) { pagesize = 1; }

        var pages = Convert.ToInt32(Math.Ceiling(count / pagesize));
        var data = _mapper.Map<IReadOnlyList<VEmpleadorDdjj>, IReadOnlyList<VEmpleadorDDJJVm>>(list);

        return new Pagination<VEmpleadorDDJJVm>
        {
            Index = request.PageIndex,
            Size = request.PageSize,
            Count = count,
            Data = data
        };
    }
}
