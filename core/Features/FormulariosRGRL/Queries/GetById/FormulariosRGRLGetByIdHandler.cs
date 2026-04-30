using core.Contracts;
using core.Exceptions;
using core.Models.FormulariosRGRL;
using core.Vms;
using core.Features.FormulariosRGRL.Specs.v0;
using AutoMapper;
using MediatR;

namespace core.Features.FormulariosRGRL.Queries.GetById;

public class FormulariosRGRLGetByIdHandler : IRequestHandler<FormRGRLGetByIdQuery, FormularioRGRLVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public FormulariosRGRLGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<FormularioRGRLVm> Handle(FormRGRLGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<RespuestaFormulario>().GetFirstOrDefaultAsync(new FormRGRLSpec(request));
        if (record == null)
            throw new NotFoundException("No se encontraro Formulario RGRL");

        return mapper.Map<FormularioRGRLVm>(record);
    }
}
