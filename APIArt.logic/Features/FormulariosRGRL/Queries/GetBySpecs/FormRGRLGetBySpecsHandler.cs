using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Models.FormulariosRGRL;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRAR.Specs;
using APIArt.logic.Features.FormulariosRGRL.Specs;
using AutoMapper;
using MediatR;


namespace APIArt.logic.Features.FormulariosRGRL.Queries.GetByCUIT;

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
            !request.CUIT.HasValue || x.RefEstablecimiento!.ReferenteDatos!.CUIT == request.CUIT);

        var list = await unitOfWork.Repository<RespuestaFormulario>().GetAllAsync(new FormRGRLSpec(request));

        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron Formularios RGRL");

        var data = mapper.Map<List<FormularioRGRLVm>>(list.OrderByDescending(x => x.CreacionFechaHora));

        return new Pagination<FormularioRGRLVm>
        {
            Count = totalRecords,
            Index = request.PageIndex ?? 1,
            Size = request.PageSize.Value > totalRecords ? totalRecords : request.PageSize.Value,
            Data = data
        };
    }
}
