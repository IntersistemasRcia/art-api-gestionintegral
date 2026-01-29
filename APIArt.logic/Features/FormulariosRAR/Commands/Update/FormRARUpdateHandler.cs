using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRAR.Commands.Update;
using APIArt.logic.Features.FormulariosRAR.Queries.GetById;
using APIArt.logic.Features.FormulariosRAR.Specs;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.FormulariosRGRL.Commands.Create;

public class FormRARUpdateHandler : IRequestHandler<FormRARUpdateCommand, FormularioRARVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMediator mediator;
    private readonly IMapper mapper;

    public FormRARUpdateHandler(IMediator mediator, IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.mediator = mediator;
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<FormularioRARVm> Handle(FormRARUpdateCommand request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<FormularioRAR>().GetFirstOrDefaultAsync(new FormRARSpec(new FormRARGetByIdQuery(request.Interno)));
        if (record == null)
            throw new NotFoundException("No existe Formulario RGRL");

        mapper.Map(request, record);

        await unitOfWork.Repository<FormularioRAR>().UpdateAsync(record);

        await unitOfWork.CommitAsync();

        return mapper.Map<FormularioRARVm>(record);
    }
}
