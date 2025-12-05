using APIArt.core.Models.Denuncias;
using APIArt.core.Vms;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;

namespace APIArt.logic.Features.Denuncias.Commands.Patch;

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
