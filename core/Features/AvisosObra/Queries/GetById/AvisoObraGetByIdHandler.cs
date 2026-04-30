using AutoMapper;
using core.Contracts;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.AvisosObra.Queries.GetById;

public class AvisoObraGetByIdHandler : IRequestHandler<AvisoObraGetByIdQuery, AvisoObraVm?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AvisoObraGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AvisoObraVm?> Handle(AvisoObraGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await _unitOfWork.Repository<AvisoObra>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id);

        if (record == null)
            return null;

        return _mapper.Map<AvisoObraVm>(record);
    }
}
