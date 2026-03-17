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

        var denunciaSiniestro = (await unitOfWork.Repository<DenunciaSiniestro>().GetAllAsync(x => x.Denuncia == entity.DenunciaNro)).OrderBy(x => x.UpdatedAt).LastOrDefault();
        if (denunciaSiniestro == null)
            throw new NotFoundException("DenunciaSiniestro no encontrado");

        // Obtener el valor de Estado del PatchDocument (si existe)
        var nuevoEstado = string.Empty;
        var estadoOp = request.PatchDocument.Operations.FirstOrDefault(op => op.path.ToLower().Equals("estado", StringComparison.OrdinalIgnoreCase));
        if (estadoOp != null)
        {
            nuevoEstado = (string)estadoOp.value;
        }
        var estadoAnt = denunciaSiniestro.Estado;

        denunciaSiniestro.Estado = nuevoEstado;
        await unitOfWork.Repository<DenunciaSiniestro>().UpdateAsync(denunciaSiniestro);

        if (entity.NroPreDenuncia == 0 && (estadoAnt.Trim() == "Borrador" || string.IsNullOrEmpty(estadoAnt.Trim())) && nuevoEstado != "Borrador")
        {
            entity.NroPreDenuncia = await unitOfWork.SqlConnection.QueryFirstOrDefaultAsync<int>("SELECT ISNULL(MAX(NroPreDenuncia), 0) + 1 FROM Denuncia");
            await unitOfWork.Repository<Denuncia>().UpdateAsync(entity);
        }

        // Guarda cambios
        await unitOfWork.CommitAsync();

        return mapper.Map<DenunciaVm>(entity);
    }
}
