using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRAR.Specs;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.FormulariosRAR.Queries.GetAll;

public class FormRARLGetAllHandler : IRequestHandler<FormRARGetAllQuery, IReadOnlyList<FormularioRARVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMediator mediator;
    private readonly IMapper mapper;

    public FormRARLGetAllHandler(IMediator mediator, IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.mediator = mediator;
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }
    public async Task<IReadOnlyList<FormularioRARVm>> Handle(FormRARGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<FormularioRAR>().GetAllAsync(new FormRARSpec());
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron Formularios RAR");

        return mapper.Map<List<FormularioRARVm>>(list.OrderByDescending(x => x.FechaCreacion));
    }
}
