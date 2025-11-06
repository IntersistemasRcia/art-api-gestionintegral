using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRAR.Specs;
using AutoMapper;
using MediatR;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


namespace APIArt.logic.Features.FormulariosRAR.Queries.GetByCUIT;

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

        var list = await unitOfWork.Repository<FormularioRAR>().GetAllAsync(new FormRARSpec(request));

        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron Formularios RAR");

        var data = mapper.Map<List<FormularioRARVm>>(list.OrderByDescending(x => x.FechaCreacion));

        return new Pagination<FormularioRARVm>
        {
            Count = totalRecords,
            Index = request.PageIndex ?? 1,
            Size = request.PageSize.Value > totalRecords ? totalRecords : request.PageSize.Value,
            Data = data
        };
    }
}
