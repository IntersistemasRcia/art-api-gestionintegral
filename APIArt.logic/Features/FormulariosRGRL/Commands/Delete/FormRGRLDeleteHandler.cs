using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models.FormulariosRGRL;
using APIArt.logic.Features.FormulariosRGRL.Specs;
using MediatR;

namespace APIArt.logic.Features.FormulariosRGRL.Commands.Delete;

internal class FormRGRLDeleteHandler : IRequestHandler<FormRGRLDeleteCommand, bool>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMediator mediator;

    public FormRGRLDeleteHandler(IUnitOfWork unitOfWork, IMediator mediator)
    {
        this.unitOfWork = unitOfWork;
        this.mediator = mediator;
    }

    public async Task<bool> Handle(FormRGRLDeleteCommand request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<RespuestaFormulario>().GetFirstOrDefaultAsync(request.Interno);
        if (record == null)
            throw new NotFoundException("No existe Formulario RGRL");

        unitOfWork.Repository<RespuestaFormulario>().DeleteAsync(record);

        await unitOfWork.CommitAsync();

        return true;
    }
}
