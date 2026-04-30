using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.Denuncias.Specs;
using core.Helpers;
using core.Models.Denuncias;
using MediatR;

namespace core.Features.Denuncias.Queries.GetDenunciaEvolucionId;

public class DenunciaEvolucionesIdHandler : IRequestHandler<DenunciaEvolucionesIdQuery, DenunciaInstanciaVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public DenunciaEvolucionesIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<DenunciaInstanciaVm> Handle(DenunciaEvolucionesIdQuery request, CancellationToken cancellationToken)
    {
        var denuncia = await unitOfWork.Repository<Denuncia>().GetFirstOrDefaultAsync(x => x.DenunciaNro == request.DenunciaNro);
        if (denuncia == null)
        {
            throw new NotFoundException("No se encontró la denuncia");
        }

        var record = await unitOfWork.Repository<DenunciaInstancia>().GetFirstOrDefaultAsync(new DenunciaInstanciasSpec(request.Interno));
        if (record == null)
        {
            throw new NotFoundException("No se encontró la evolución de la denuncia");
        }

        record.TrimAllStrings();

        try
        {
            var data = mapper.Map<DenunciaInstanciaVm>(record);
            return data;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al mapear DenunciaInstancia: {ex.Message}");
            throw;
        }
    }
}
