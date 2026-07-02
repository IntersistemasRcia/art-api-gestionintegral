using core.Contracts;
using core.Exceptions;
using core.Models.FormulariosRGRL;
using core.Features.FormulariosRGRL.Specs.v0;
using MediatR;

namespace core.Features.FormulariosRGRL.Commands.Delete;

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

        unitOfWork.Repository<RespuestaFormulario>().Delete(record);

        await unitOfWork.CommitAsync();

        return true;
    }
}
