using APIArt.core.Contracts;
using APIArt.core.Models.Denuncias;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.Denuncias.Commands.Create;

public class DenunciaCreateHandler : IRequestHandler<DenunciaCreateCommand, DenunciaVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public DenunciaCreateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<DenunciaVm> Handle(DenunciaCreateCommand request, CancellationToken cancellationToken)
    {
        var record = mapper.Map<Denuncia>(request);

        await unitOfWork.Repository<Denuncia>().AddAsync(record);

        await unitOfWork.CommitAsync();

        return mapper.Map<DenunciaVm>(record);
    }
}
