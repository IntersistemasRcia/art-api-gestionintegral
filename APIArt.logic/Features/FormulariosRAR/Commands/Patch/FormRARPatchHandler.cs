using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRAR.Queries.GetById;
using APIArt.logic.Features.FormulariosRAR.Specs;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.FormulariosRAR.Commands.Patch;

public class FormRARPatchHandler : IRequestHandler<FormRARPatchCommand, FormularioRARVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public FormRARPatchHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        this.mapper = mapper;
        this.unitOfWork = unitOfWork;
    }

    public async Task<FormularioRARVm> Handle(FormRARPatchCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.Repository<FormularioRAR>().GetFirstOrDefaultAsync(new FormRARSpec(new FormRARGetByIdQuery(request.Interno)));

        if (entity == null)
            throw new NotFoundException("Formulario RAR no encontrado.");

        var estab = await unitOfWork.Repository<RefEstablecimiento>().GetFirstOrDefaultAsync(int.Parse(request.PatchDocument.Operations.FirstOrDefault(x => x.path == "/InternoEstablecimiento").value.ToString()));
        if (estab == null)
            throw new BadRequestException("El establecimiento indicado no existe.");

        mapper.Map(request, entity);
        request.PatchDocument.ApplyTo(entity);

        // Guarda cambios
        await unitOfWork.CommitAsync();

        return mapper.Map<FormularioRARVm>(entity);
    }
}
