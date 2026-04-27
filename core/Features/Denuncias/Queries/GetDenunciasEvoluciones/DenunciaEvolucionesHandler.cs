using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.Denuncias.Specs;
using core.Helpers;
using core.Models.Denuncias;
using MediatR;

namespace core.Features.Denuncias.Queries.GetDenunciasEvoluciones;

public class DenunciaEvolucionesHandler : IRequestHandler<DenunciaEvolucionesQuery, IReadOnlyList<DenunciaInstanciaVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public DenunciaEvolucionesHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<DenunciaInstanciaVm>> Handle(DenunciaEvolucionesQuery request, CancellationToken cancellationToken)
    {
        var denuncia = await unitOfWork.Repository<Denuncia>().GetFirstOrDefaultAsync(x => x.DenunciaNro == request.DenunciaId);
        if (denuncia == null)
        {
            throw new NotFoundException("No se encontró la denuncia");
        }

        var records = await unitOfWork.Repository<DenunciaInstancia>().GetAllAsync(new DenunciaInstanciasSpec(request.DenunciaId, true));

        foreach (var record in records)
        {
            record.TrimAllStrings();
        }

        try
        {
            var data = mapper.Map<IReadOnlyList<DenunciaInstanciaVm>>(records);
            return data;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al mapear DenunciaInstancia: {ex.Message}");
            throw;
        }
    }
}
