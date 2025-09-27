using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models.FormulariosRGRL;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRGRL.Specs;
using AutoMapper;
using MediatR;


namespace APIArt.logic.Features.FormulariosRGRL.Queries.GetByCUIT;

public class FormulariosRGRLGetByCUITHandler : IRequestHandler<FormulariosRGRLGetByCUITQuery, IReadOnlyList<FormularioRGRLVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public FormulariosRGRLGetByCUITHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<FormularioRGRLVm>> Handle(FormulariosRGRLGetByCUITQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<RespuestaFormulario>().GetAllAsync(new FormulariosRGRLSpec(request));
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron Formularios RGRL");

        return mapper.Map<List<FormularioRGRLVm>>(list.OrderByDescending(x => x.CreacionFechaHora));
    }
}
