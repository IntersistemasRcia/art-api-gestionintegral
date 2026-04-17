using core.Models.FormulariosRAR;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;

namespace core.Features.FormulariosRAR.Commands.Patch;

public class FormRARPatchCommand : IRequest<FormularioRARVm>
{
    public int Interno { get; set; }
    public JsonPatchDocument<FormularioRAR> PatchDocument { get; set; }

    public FormRARPatchCommand(int interno, JsonPatchDocument<FormularioRAR> patchDocument)
    {
        Interno = interno;
        PatchDocument = patchDocument;
    }
}
