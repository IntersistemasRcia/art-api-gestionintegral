using MediatR;

namespace APIArt.logic.Features.FormulariosRGRL.Commands.Delete;

public class FormRGRLDeleteCommand : IRequest<bool>
{
    public FormRGRLDeleteCommand(int interno)
    {
        Interno = interno;
    }

    public int Interno { get; set; }
}
