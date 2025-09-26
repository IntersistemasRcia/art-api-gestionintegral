using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models.FormulariosRGRL;
using APIArt.logic.Features.Formularios.Specs;
using APIArt.Vms;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.Formularios.Queries.GetAll;

public class FormulariosHandler : IRequestHandler<FormulariosGetAllQuery, IReadOnlyList<FormularioVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public FormulariosHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<FormularioVm>> Handle(FormulariosGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<Formulario>().GetAllAsync(new FormulariosSpec());
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron RefEmpleadores");

        return mapper.Map<List<FormularioVm>>(list);
    }
}
