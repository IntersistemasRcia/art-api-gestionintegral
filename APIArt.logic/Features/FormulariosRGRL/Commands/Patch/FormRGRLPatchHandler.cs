using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using APIArt.core.Models.FormulariosRGRL;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRGRL.Queries.GetById;
using APIArt.logic.Features.FormulariosRGRL.Specs;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.FormulariosRGRL.Commands.Patch;

public class FormRGRLPatchHandler : IRequestHandler<FormRGRLPatchCommand, FormularioRGRLVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public FormRGRLPatchHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        this.mapper = mapper;
        this.unitOfWork = unitOfWork;
    }

    public async Task<FormularioRGRLVm> Handle(FormRGRLPatchCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.Repository<RespuestaFormulario>().GetFirstOrDefaultAsync(new FormRGRLSpec(new FormulariosRGRLGetByIdQuery(request.Interno)));

        if (entity == null)
            throw new NotFoundException("Formulario RGRL no encontrado.");

        var estab = await unitOfWork.Repository<RefEstablecimiento>().GetFirstOrDefaultAsync(int.Parse(request.PatchDocument.Operations.FirstOrDefault(x => x.path == "/InternoEstablecimiento").value.ToString()));
        if (estab == null)
            throw new BadRequestException("El establecimiento indicado no existe.");

        mapper.Map(request, entity);
        request.PatchDocument.ApplyTo(entity);

        // Guarda cambios
        await unitOfWork.CommitAsync();

        return mapper.Map<FormularioRGRLVm>(entity);
    }
}
