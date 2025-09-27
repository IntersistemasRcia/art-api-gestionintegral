using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models.FormulariosRGRL;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRGRL.Specs;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.FormulariosRGRL.Queries.GetAll;

public class FormulariosRGRLGetAllHandler : IRequestHandler<FormulariosRGRLGetAllQuery, IReadOnlyList<FormularioRGRLVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMediator mediator;
    private readonly IMapper mapper;

    public FormulariosRGRLGetAllHandler(IMediator mediator, IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.mediator = mediator;
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }
    public async Task<IReadOnlyList<FormularioRGRLVm>> Handle(FormulariosRGRLGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<RespuestaFormulario>().GetAllAsync(new FormulariosRGRLSpec());
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron Formularios RGRL");

        return mapper.Map<List<FormularioRGRLVm>>(list.OrderByDescending(x => x.CreacionFechaHora));
    }
}
