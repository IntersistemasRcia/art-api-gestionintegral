using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRAR.Queries.GetById;
using APIArt.logic.Features.FormulariosRAR.Specs;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.FormRAR.Queries.GetById;

public class FormRARGetByIdHandler : IRequestHandler<FormRARGetByIdQuery, FormularioRARVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public FormRARGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<FormularioRARVm> Handle(FormRARGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<FormularioRAR>().GetFirstOrDefaultAsync(new FormRARSpec(request));
        if (record == null)
            throw new NotFoundException("No se encontraro Formulario RAR");

        return mapper.Map<FormularioRARVm>(record);
    }
}
