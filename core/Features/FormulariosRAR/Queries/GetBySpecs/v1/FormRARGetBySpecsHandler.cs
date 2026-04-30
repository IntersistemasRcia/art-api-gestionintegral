using core.Contracts;
using core.Exceptions;
using core.Models.FormulariosRAR;
using core.Vms;
using core.Features.FormulariosRAR.Specs.v1;
using AutoMapper;
using MediatR;
using Dapper;


namespace core.Features.FormulariosRAR.Queries.GetBySpecs.v1;

public class ForRARGetBySpecsV1Handler : IRequestHandler<FormRARGetBySpecsV1Query, Pagination<FormularioRARVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;
    private readonly IUsuarioService usuarioService;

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

        if (request.RolName != "Administrador")
        {
            var usuarioEmpresas = await unitOfWork.SqlConnection.QueryAsync<int>("SELECT EmpresaId FROM [ARTAuth].[dbo].[UsuariosEmpresas] WHERE UsuarioId = @UserId", new { UserId = usuarioService.GetUserId() });

            usuarioService.TieneAccesoEmpresas(request.EmpresasId, usuarioEmpresas.ToList());
        }

        var totalRecords = await unitOfWork.Repository<FormularioRAR>().CountAsync(x =>
            (request.RolName == "Administrador" || request.EmpresasId.Contains(x.RefEstablecimiento!.ReferenteDatos!.Interno))
            && (!request.FechaPresentacion.HasValue || x.FechaPresentacion == request.FechaPresentacion.Value)
            && (!request.RefEstablecimientoId.HasValue || x.InternoEstablecimiento == request.RefEstablecimientoId.Value));

        // Implementación de paginación
        request.PageIndex = Math.Max(1, request.PageIndex);
        request.PageSize = Math.Max(1, request.PageSize);

        var list = await unitOfWork.Repository<FormularioRAR>().GetAllAsync(new FormRARSpecV1(request));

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
