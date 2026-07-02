using core.Contracts;
using core.Exceptions;
using core.Helpers;
using core.Models.Denuncias;
using core.Vms;
using core.Features.Denuncias.Specs;
using AutoMapper;
using MediatR;

namespace core.Features.Denuncias.Queries.GetById;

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
