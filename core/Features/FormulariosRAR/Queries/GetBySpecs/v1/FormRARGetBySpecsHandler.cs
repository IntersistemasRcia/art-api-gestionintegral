using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.FormulariosRAR.Specs.v1;
using core.Models;
using core.Models.FormulariosRAR;
using core.Models.FormulariosRGRL;
using core.Vms;
using Dapper;
using MediatR;
using System.Linq.Expressions;


namespace core.Features.FormulariosRAR.Queries.GetBySpecs.v1;

public class ForRARGetBySpecsV1Handler : IRequestHandler<FormRARGetBySpecsV1Query, Pagination<FormularioRARVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;
    private readonly IUsuarioService usuarioService;

    private string[] rolesAdmin = new[] { "Administrador", "AdministradorArt" };

    public ForRARGetBySpecsV1Handler(IUnitOfWork unitOfWork, IMapper mapper, IUsuarioService usuarioService)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
        this.usuarioService = usuarioService;
    }

    public async Task<Pagination<FormularioRARVm>> Handle(FormRARGetBySpecsV1Query request, CancellationToken cancellationToken)
    {
        var rolName = usuarioService.GetRolName();
        request.RolName = rolName;
        if (!rolesAdmin.Contains(rolName))
        {
            if (request.EmpresasId == null || !request.EmpresasId.Any())
            {
                throw new BadRequestException("Debe especificar las empresas para filtrar por el Rol del usuario");
            }
            //else
            //{
            //    var usuarioEmpresas = (await unitOfWork.ARTAuthConnection.QueryAsync<UsuarioEmpresa>("SELECT * FROM UsuariosEmpresas WHERE UsuarioId = @UserId", new { UserId = usuarioService.GetUserId() })).ToList();

            //    usuarioService.TieneAccesoEmpresas(request.EmpresasId, usuarioEmpresas.Select(x => x.EmpresaId).ToList());
            //}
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

        Expression<Func<FormularioRAR, bool>> filter = x =>
            ((rolesAdmin.Contains(request.RolName) && (request.EmpresasId == null || !request.EmpresasId.Any())) || request.EmpresasId.Contains(x.RefEstablecimiento!.ReferenteDatos!.Interno))
            && (!request.FechaPresentacion.HasValue || x.FechaPresentacion == request.FechaPresentacion.Value)
            && (!request.RefEstablecimientoId.HasValue || x.InternoEstablecimiento == request.RefEstablecimientoId.Value)
            && (request.SoloVigentes != true || (x.RefEstablecimiento!.ReferenteDatos!.CUIT.HasValue && cuitsVigentes.Contains(x.RefEstablecimiento.ReferenteDatos.CUIT.Value)));

        var totalRecords = await unitOfWork.Repository<FormularioRAR>().CountAsync(filter);

        // Implementación de paginación
        request.PageIndex = Math.Max(1, request.PageIndex);
        request.PageSize = Math.Max(1, request.PageSize);

        var list = await unitOfWork.Repository<FormularioRAR>().GetAllAsync(new FormRARSpecV1(request) { Criteria = filter });

        var data = mapper.Map<List<FormularioRARVm>>(list);

        return new Pagination<FormularioRARVm>
        {
            Count = totalRecords,
            Index = request.PageIndex,
            Size = request.PageSize > totalRecords ? totalRecords : request.PageSize,
            Data = data
        };
    }
}
