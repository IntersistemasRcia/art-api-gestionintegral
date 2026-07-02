using core.Contracts;
using core.Exceptions;
using core.Models.FormulariosRAR;
using core.Vms;
using core.Features.FormulariosRAR.Specs.v0;
using AutoMapper;
using MediatR;

namespace core.Features.FormulariosRAR.Queries.GetBySpecs.v0;

public class ForRARGetBySpecsHandler : IRequestHandler<FormRARGetBySpecsQuery, Pagination<FormularioRARVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public ForRARGetBySpecsHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<Pagination<FormularioRARVm>> Handle(FormRARGetBySpecsQuery request, CancellationToken cancellationToken)
    {
        var totalRecords = await unitOfWork.Repository<FormularioRAR>().CountAsync(x =>
            (!request.CUIT.HasValue || x.RefEstablecimiento!.ReferenteDatos!.CUIT == request.CUIT)
            && (!request.FechaPresentacion.HasValue || x.FechaPresentacion == request.FechaPresentacion.Value)
            && (!request.RefEstablecimientoId.HasValue || x.InternoEstablecimiento == request.RefEstablecimientoId.Value));

        // Implementación de paginación
        request.PageIndex = Math.Max(1, request.PageIndex);
        request.PageSize = Math.Max(1, request.PageSize);

        var list = await unitOfWork.Repository<FormularioRAR>().GetAllAsync(new FormRARSpec(request));

        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron Formularios RAR");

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
