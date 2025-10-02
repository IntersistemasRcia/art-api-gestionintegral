using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Vms;
using APIArt.logic.Features.AgentesCausantes.Queries.GetAll;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.AgentesCausantes.Queries.GetAll;

public class AgentesCausantesGetAllHandler : IRequestHandler<AgentesCausantesGetAllQuery, IReadOnlyList<RefAgenteCausanteVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AgentesCausantesGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<RefAgenteCausanteVm>> Handle(AgentesCausantesGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await _unitOfWork.Repository<RefAgenteCausante>().GetAllAsync();
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron Agentes Causantes");

        return _mapper.Map<List<RefAgenteCausanteVm>>(list);
    }
}
