using core.Contracts;
using core.Exceptions;
using core.Models.FormulariosRGRL;
using core.Features.Formularios.Specs;
using core.Vms;
using AutoMapper;
using MediatR;

namespace core.Features.Formularios.Queries.GetAll;

public class TiposFormulariosRGRLGetAllHandler : IRequestHandler<TiposFormulariosRGRLGetAllQuery, IReadOnlyList<TipoFormularioRGRLVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public TiposFormulariosRGRLGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<TipoFormularioRGRLVm>> Handle(TiposFormulariosRGRLGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<Formulario>().GetAllAsync(new TiposFormulariosRGRLSpec());
        if (list == null || !list.Any())
            return new List<TipoFormularioRGRLVm>();

        return mapper.Map<List<TipoFormularioRGRLVm>>(list);
    }
}
