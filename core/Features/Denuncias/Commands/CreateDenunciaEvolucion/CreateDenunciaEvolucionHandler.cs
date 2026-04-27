using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models.Denuncias;
using MediatR;

namespace core.Features.Denuncias.Commands.CreateDenunciaEvolucion;

public class CreateDenunciaEvolucionHandler : IRequestHandler<CreateDenunciaEvolucionCommand, DenunciaInstanciaVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public CreateDenunciaEvolucionHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<DenunciaInstanciaVm> Handle(CreateDenunciaEvolucionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var denuncia = await unitOfWork.Repository<Denuncia>().GetFirstOrDefaultAsync(x => x.DenunciaNro == request.Denuncia);
            if (denuncia == null)
            {
                throw new BadRequestException($"No se encontró la denuncia con ID {request.Denuncia}");
            }

            var record = mapper.Map<DenunciaInstancia>(request);

            await unitOfWork.BeginTransactionAsync();

            await unitOfWork.Repository<DenunciaInstancia>().AddAsync(record);

            await unitOfWork.CommitAsync();

            return mapper.Map<DenunciaInstanciaVm>(record);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.InnerException?.Message);
            throw;
        }
    }
}
