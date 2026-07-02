using core.Contracts;
using core.Exceptions;
using core.Models.FormulariosRGRL;
using core.Vms;
using core.Features.FormulariosRGRL.Specs.v0;
using AutoMapper;
using MediatR;

namespace core.Features.FormulariosRGRL.Queries.GetAll;

public class FormRGRLGetAllHandler : IRequestHandler<FormRGRLGetAllQuery, IReadOnlyList<FormularioRGRLVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMediator mediator;
    private readonly IMapper mapper;

    public FormRGRLGetAllHandler(IMediator mediator, IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.mediator = mediator;
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }
    public async Task<IReadOnlyList<FormularioRGRLVm>> Handle(FormRGRLGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<RespuestaFormulario>().GetAllAsync(new FormRGRLSpec());
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron Formularios RGRL");

        return mapper.Map<List<FormularioRGRLVm>>(list.OrderByDescending(x => x.CreacionFechaHora));
    }
}
