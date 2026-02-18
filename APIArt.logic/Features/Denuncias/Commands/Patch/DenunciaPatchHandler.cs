using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using APIArt.core.Models.Denuncias;
using APIArt.core.Vms;
using AutoMapper;
using Dapper;
using MediatR;

namespace APIArt.logic.Features.Denuncias.Commands.Patch;

public class DenunciaPatchHandler : IRequestHandler<DenunciaPatchCommand, DenunciaVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public DenunciaPatchHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        this.mapper = mapper;
        this.unitOfWork = unitOfWork;
    }

    public async Task<DenunciaVm> Handle(DenunciaPatchCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.Repository<Denuncia>().GetFirstOrDefaultAsync(request.Interno);

        if (entity == null)
            throw new NotFoundException("Denuncia no encontrada");

        // Obtener el valor de Estado del PatchDocument (si existe)
        long nuevoEstado = 0;
        var estadoOp = request.PatchDocument.Operations.FirstOrDefault(op => op.path.ToLower().Equals("estado", StringComparison.OrdinalIgnoreCase));
        if (estadoOp != null)
        {
            nuevoEstado = (long)estadoOp.value;
        }
        var estadoAnt = entity.Estado;

        mapper.Map(request, entity);
        request.PatchDocument.ApplyTo(entity);        

        if (entity.NroPreDenuncia == 0 && estadoAnt == DenunciaEstadoEnum.Borrador && nuevoEstado != (int)DenunciaEstadoEnum.Borrador)
        {
            entity.NroPreDenuncia = await unitOfWork.SqlConnection.QueryFirstOrDefaultAsync<int>("SELECT ISNULL(MAX(NroPreDenuncia), 0) + 1 FROM Denuncia");

            await unitOfWork.Repository<Denuncia>().UpdateAsync(entity);
        }

        // Guarda cambios
        await unitOfWork.CommitAsync();

        return mapper.Map<DenunciaVm>(entity);
    }
}
