using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.FormulariosRGRL.Queries.GetBySpecs.v1;
using core.Features.FormulariosRGRL.Specs.v1;
using core.Models.ARTAuth;
using core.Models.FormulariosRGRL;
using core.Vms;
using Dapper;
using MediatR;


namespace core.Features.FormulariosRGRL.Queries.GetByCUIT.v1;

public class FormRGRLGetBySpecsV1Handler : IRequestHandler<FormRGRLGetBySpecsV1Query, Pagination<FormularioRGRLVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;
    private readonly IUsuarioService usuarioService;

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

        if (rolName != "Administrador")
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

        var totalRecords = await unitOfWork.Repository<RespuestaFormulario>().CountAsync(x =>
            (request.RolName == "Administrador" && (request.EmpresasId == null || !request.EmpresasId.Any())) || request.EmpresasId.Contains(x.RefEstablecimiento!.ReferenteDatos!.Interno));
        

        // Implementación de paginación
        request.PageIndex = Math.Max(1, request.PageIndex);
        request.PageSize = Math.Max(1, request.PageSize);
        var list = await unitOfWork.Repository<RespuestaFormulario>().GetAllAsync(new FormRGRLSpecV1(request));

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
