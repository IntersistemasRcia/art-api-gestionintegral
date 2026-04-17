using MediatR;

namespace core.Features.FormulariosRAR.Commands.Delete;

public class FormRARDeleteCommand : IRequest<bool>
{
    public FormRARDeleteCommand(int interno)
    {
        Interno = interno;
    }

    public int Interno { get; set; }
}
