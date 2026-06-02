using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.FormulariosRGRL.Specs.v0;
using core.Models.FormulariosRAR;
using core.Models.FormulariosRGRL;
using core.Vms;
using MediatR;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace core.Features.FormulariosRGRL.Queries.GetBySpecs.v0;

public class FormRGRLGetBySpecsHandler : IRequestHandler<FormRGRLGetBySpecsQuery, Pagination<FormularioRGRLVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public FormRGRLGetBySpecsHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<Pagination<FormularioRGRLVm>> Handle(FormRGRLGetBySpecsQuery request, CancellationToken cancellationToken)
    {
        var totalRecords = await unitOfWork.Repository<RespuestaFormulario>().CountAsync(x =>
            !request.CUIT.HasValue || x.RefEstablecimiento!.ReferenteDatos!.CUIT == request.CUIT &&
            (!request.SoloCompletados.HasValue || request.SoloCompletados == false || x.CompletadoFechaHora != null));

        // Implementación de paginación
        request.PageIndex = Math.Max(1, request.PageIndex);
        request.PageSize = Math.Max(1, request.PageSize);
        var list = await unitOfWork.Repository<RespuestaFormulario>().GetAllAsync(new FormRGRLSpec(request));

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
