using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models.FormulariosRGRL;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRGRL.Specs;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.FormulariosRGRL.Queries.GetById;

public class FormulariosRGRLGetByIdHandler : IRequestHandler<FormulariosRGRLGetByIdQuery, FormularioRGRLVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public FormulariosRGRLGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<FormularioRGRLVm> Handle(FormulariosRGRLGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<RespuestaFormulario>().GetFirstOrDefaultAsync(new FormulariosRGRLSpec(request));
        if (record == null)
            throw new NotFoundException("No se encontraro Formulario RGRL");

        return mapper.Map<FormularioRGRLVm>(record);
    }
}
