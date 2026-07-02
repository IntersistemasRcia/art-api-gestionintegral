using core.Models.Denuncias;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;

namespace core.Features.Denuncias.Commands.Patch;

public class DenunciaPatchCommand : IRequest<DenunciaVm>
{
    public int Interno { get; set; }
    public JsonPatchDocument<Denuncia> PatchDocument { get; set; }

    public DenunciaPatchCommand(int interno, JsonPatchDocument<Denuncia> patchDocument)
    {
        Interno = interno;
        PatchDocument = patchDocument;
    }
}
