using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models.FormulariosRAR;
using MediatR;

namespace APIArt.logic.Features.FormulariosRAR.Commands.Delete;

internal class FormRARDeleteHandler : IRequestHandler<FormRARDeleteCommand, bool>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMediator mediator;

    public FormRARDeleteHandler(IUnitOfWork unitOfWork, IMediator mediator)
    {
        this.unitOfWork = unitOfWork;
        this.mediator = mediator;
    }

    public async Task<bool> Handle(FormRARDeleteCommand request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<FormularioRAR>().GetFirstOrDefaultAsync(request.Interno);
        if (record == null)
            throw new NotFoundException("No existe Formulario RAR");

        unitOfWork.Repository<FormularioRAR>().DeleteAsync(record);

        await unitOfWork.CommitAsync();

        return true;
    }
}
