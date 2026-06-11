using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.Denuncias.Specs;
using core.Helpers;
using core.Models.Denuncias;
using core.Vms;
using MediatR;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace core.Features.Denuncias.Queries.GetAll;

public class DenunciasGetAllHandler : IRequestHandler<DenunciasGetAllQuery, Pagination<DenunciaGetAllVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;
    private readonly IUsuarioService usuarioService;

    private string[] rolesAdmin = new[] { "Administrador", "AdministradorArt" };

    public DenunciasGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper, IUsuarioService usuarioService)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
        this.usuarioService = usuarioService;
    }

    public async Task<Pagination<DenunciaGetAllVm>> Handle(DenunciasGetAllQuery request, CancellationToken cancellationToken)
    {
        // Implementación de paginación
        request.PageIndex = Math.Max(1, request.PageIndex);
        request.PageSize = Math.Max(1, request.PageSize);

        var rolName = usuarioService.GetRolName();
        request.RolName = rolName;

        if (!rolesAdmin.Contains(rolName))
        {
            if (request.EmpCuit == null || !request.EmpCuit.Any())
            {
                throw new BadRequestException("Debe especificar las empresas para filtrar por el Rol del usuario");
            }
        }

        Expression<Func<Denuncia, bool>> criteria = x => true;
        if (request.EmpCuit != null && request.EmpCuit.Any())
            criteria = criteria.And(x => request.EmpCuit.Contains((long)x.EmpCuit));

        if (!string.IsNullOrEmpty(request.Estado))
            criteria = criteria.And(x => x.DenunciaSiniestros.OrderByDescending(y => y.UpdatedAt).FirstOrDefault().Estado == request.Estado);

        if (request.Tipo != DenunciaTipoFiltro.Todas)
        {
            if (request.Tipo == DenunciaTipoFiltro.PreDenuncias)
                criteria = criteria.And(x => x.NroPreDenuncia != 0);
            else if (request.Tipo == DenunciaTipoFiltro.DenunciasRegistradas)
                criteria = criteria.And(x => x.NroPreDenuncia == 0);
        }

        var totalRecords = await unitOfWork.Repository<Denuncia>().CountAsync(criteria);
        
        if (totalRecords == 0) 
        {
            throw new NotFoundException("No se encontraron Denuncias");
        }
        
        var list = await unitOfWork.Repository<Denuncia>().GetAllAsync(new DenunciasSpec(request));
        if (list.Count == 0) 
        {
            throw new NotFoundException("No se encontraron Denuncias");
        }

        foreach (var item in list)
        {
            item.TrimAllStrings();
        }
        var data = mapper.Map<List<DenunciaGetAllVm>>(list);

        return new Pagination<DenunciaGetAllVm>
        {
            Count = totalRecords,
            Index = request.PageIndex,
            Size = request.PageSize > totalRecords ? totalRecords : request.PageSize,
            Data = data
        };
    }
}
