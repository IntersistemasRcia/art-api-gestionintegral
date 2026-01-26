using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models.FormulariosRGRL;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRGRL.Commands.Update;
using APIArt.logic.Features.FormulariosRGRL.Queries.GetById;
using APIArt.logic.Features.FormulariosRGRL.Specs;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.FormulariosRGRL.Commands.Create;

public class FormRGRLUpdateHandler : IRequestHandler<FormRGRLUpdateCommand, FormularioRGRLVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMediator mediator;
    private readonly IMapper mapper;

    public FormRGRLUpdateHandler(IMediator mediator, IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.mediator = mediator;
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<FormularioRGRLVm> Handle(FormRGRLUpdateCommand request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<RespuestaFormulario>().GetFirstOrDefaultAsync(new FormRGRLSpec(new FormRGRLGetByIdQuery(request.Interno)));
        if (record == null)
            throw new NotFoundException($"No existe Formulario RGRL {request.Interno}");

        mapper.Map(request, record, typeof(FormRGRLUpdateCommand), typeof(RespuestaFormulario));

        await unitOfWork.Repository<RespuestaFormulario>().UpdateAsync(record);

        await unitOfWork.CommitAsync();

        return mapper.Map<FormularioRGRLVm>(record);
    }
}
