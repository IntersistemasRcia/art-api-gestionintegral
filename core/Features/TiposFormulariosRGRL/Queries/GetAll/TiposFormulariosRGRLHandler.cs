using core.Contracts;
using core.Exceptions;
using core.Models.FormulariosRGRL;
using core.Features.Formularios.Specs;
using core.Vms;
using AutoMapper;
using MediatR;

namespace core.Features.Formularios.Queries.GetAll;

public class TiposFormulariosRGRLHandler : IRequestHandler<TiposFormulariosRGRLGetAllQuery, IReadOnlyList<TipoFormularioRGRLVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public TiposFormulariosRGRLHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<TipoFormularioRGRLVm>> Handle(TiposFormulariosRGRLGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<Formulario>().GetAllAsync(new TiposFormulariosRGRLSpec());
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron RefEmpleadores");

        return mapper.Map<List<TipoFormularioRGRLVm>>(list);
    }
}
