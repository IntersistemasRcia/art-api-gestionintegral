using core.Models.FormulariosRGRL;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;

namespace core.Features.FormulariosRGRL.Commands.Patch;

public class FormRGRLPatchCommand : IRequest<FormularioRGRLVm>
{
    public int Interno { get; set; }
    public JsonPatchDocument<RespuestaFormulario> PatchDocument { get; set; }

    public FormRGRLPatchCommand(int interno, JsonPatchDocument<RespuestaFormulario> patchDocument)
    {
        Interno = interno;
        PatchDocument = patchDocument;
    }
}
