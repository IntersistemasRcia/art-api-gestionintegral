using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.FormulariosRAR.Commands.Create;

public class FormRARCreateHandler : IRequestHandler<FormRARCreateCommand, FormularioRARVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMediator mediator;
    private readonly IMapper mapper;

    public FormRARCreateHandler(IMediator mediator, IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.mediator = mediator;
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<FormularioRARVm> Handle(FormRARCreateCommand request, CancellationToken cancellationToken)
    {       
        var establecimiento = await unitOfWork.Repository<RefEstablecimiento>().GetFirstOrDefaultAsync(request.InternoEstablecimiento);
        if (establecimiento == null)
            throw new BadRequestException("No existe Establecimiento");

        establecimiento.SRTLocalidad = await unitOfWork.Repository<SRTLocalidad>().GetFirstOrDefaultAsync(establecimiento.SRTLocalidadInterno.Value);

        var entity = mapper.Map<FormularioRAR>(request);
        entity.RefEstablecimiento = establecimiento;        

        await unitOfWork.Repository<FormularioRAR>().AddAsync(entity);

        await unitOfWork.CommitAsync();

        return mapper.Map<FormularioRARVm>(entity);
    }
}
