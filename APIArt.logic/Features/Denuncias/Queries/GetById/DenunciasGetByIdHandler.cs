using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Helpers;
using APIArt.core.Models.Denuncias;
using APIArt.core.Vms;
using APIArt.logic.Features.Denuncias.Specs;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.Denuncias.Queries.GetById;

public class DenunciasGetByIdHandler : IRequestHandler<DenunciasGetByIdQuery, DenunciaVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public DenunciasGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<DenunciaVm> Handle(DenunciasGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<Denuncia>().GetFirstOrDefaultAsync(new DenunciasSpec(request.Interno));
        if (record == null)
        {
            throw new NotFoundException("No se encontraro Denuncia");
        }

        record.TrimAllStrings();

        try
        {
            var data = mapper.Map<DenunciaVm>(record);
            return data;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al mapear Denuncia: {ex.Message}");
            throw;
        }
        
    }
}
