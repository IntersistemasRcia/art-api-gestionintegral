using core.Contracts;
using core.Exceptions;
using core.Helpers;
using core.Models.Denuncias;
using core.Vms;
using core.Features.Denuncias.Specs;
using AutoMapper;
using MediatR;

namespace core.Features.Denuncias.Queries.GetAll;

public class DenunciasGetAllHandler : IRequestHandler<DenunciasGetAllQuery, Pagination<DenunciaGetAllVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;
    private readonly IUsuarioService usuarioService;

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

        if (rolName != "Administrador")
        {
            if (request.EmpCuit == null || !request.EmpCuit.Any())
            {
                throw new BadRequestException("Debe especificar las empresas para filtrar por el Rol del usuario");
            }
        }

        var totalRecords = await unitOfWork.Repository<Denuncia>().CountAsync(x =>
            (request.RolName == "Administrador" && (request.EmpCuit == null || !request.EmpCuit.Any())) || request.EmpCuit.Contains((long)x.EmpCuit)
            && (string.IsNullOrEmpty(request.Estado) || x.DenunciaSiniestros.Any(y => y.Estado.Trim() == request.Estado))
            && (request.Tipo == DenunciaTipoFiltro.Todas
                || (request.Tipo == DenunciaTipoFiltro.PreDenuncias && x.NroPreDenuncia != 0)
                || (request.Tipo == DenunciaTipoFiltro.DenunciasRegistradas && x.NroPreDenuncia == 0)),
            "DenunciaSiniestros");
        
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
