using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.FormulariosRGRL.Queries.GetBySpecs.v1;
using core.Features.FormulariosRGRL.Specs.v1;
using core.Models;
using core.Models.ARTAuth;
using core.Models.FormulariosRGRL;
using core.Vms;
using Dapper;
using MediatR;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


namespace core.Features.FormulariosRGRL.Queries.GetByCUIT.v1;

public class FormRGRLGetBySpecsV1Handler : IRequestHandler<FormRGRLGetBySpecsV1Query, Pagination<FormularioRGRLVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;
    private readonly IUsuarioService usuarioService;

    private string[] rolesAdmin = new[] { "Administrador", "AdministradorArt" };

    public FormRGRLGetBySpecsV1Handler(IUnitOfWork unitOfWork, IMapper mapper, IUsuarioService usuarioService)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
        this.usuarioService = usuarioService;
    }

    public async Task<Pagination<FormularioRGRLVm>> Handle(FormRGRLGetBySpecsV1Query request, CancellationToken cancellationToken)
    {
        var rolName = usuarioService.GetRolName();
        request.RolName = rolName;

        if (!rolesAdmin.Contains(rolName))
        {
            if (request.EmpresasId == null || !request.EmpresasId.Any())
            {
                throw new BadRequestException("Debe especificar las empresas para filtrar por el Rol del usuario");
            }            
        }

        HashSet<double> cuitsVigentes = new();
        if (request.SoloVigentes == true)
        {
            var hoy = DateOnly.FromDateTime(DateTime.Today);
            var polizasVigentes = await unitOfWork.Repository<VPoliza>().GetAllAsync(p =>
                p.Cuit.HasValue &&
                p.VigenciaDesde.HasValue && p.VigenciaHasta.HasValue &&
                p.VigenciaDesde.Value <= hoy && p.VigenciaHasta.Value >= hoy);

            cuitsVigentes = polizasVigentes.Select(p => p.Cuit!.Value).ToHashSet();
        }

        Expression<Func<RespuestaFormulario, bool>> criteria = x => 
            (rolesAdmin.Contains(request.RolName) && (request.EmpresasId == null || !request.EmpresasId.Any()) || request.EmpresasId.Contains(x.RefEstablecimiento!.ReferenteDatos!.Interno)) &&
            (!request.SoloCompletados.HasValue || request.SoloCompletados == false || x.CompletadoFechaHora != null) &&
            (request.SoloVigentes != true || (x.RefEstablecimiento!.ReferenteDatos!.CUIT.HasValue && cuitsVigentes.Contains(x.RefEstablecimiento.ReferenteDatos.CUIT.Value)));
        var totalRecords = await unitOfWork.Repository<RespuestaFormulario>().CountAsync(criteria);
        

        // Implementación de paginación
        request.PageIndex = Math.Max(1, request.PageIndex);
        request.PageSize = Math.Max(1, request.PageSize);
        var list = await unitOfWork.Repository<RespuestaFormulario>().GetAllAsync(new FormRGRLSpecV1(request) { Criteria = criteria });

        var data = mapper.Map<List<FormularioRGRLVm>>(list);

        return new Pagination<FormularioRGRLVm>
        {
            Count = totalRecords,
            Index = request.PageIndex,
            Size = request.PageSize > totalRecords ? totalRecords : request.PageSize,
            Data = data
        };
    }
}
