using APIArt.Controllers;
using ArtApiGestionIntegral.logic.Features.Email.Commands.Send;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ArtApiGestionIntegral.Controllers;

public class EmailController : BaseApiController
{
    private IMediator _mediator;

    public EmailController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> EnviarCorreoAsync([FromBody] SendEmailCommand request)
    {
        try
        {
            await _mediator.Send(request);

            return Ok("Correo electrónico enviado!");
        }
        catch (Exception)
        {
            return StatusCode(500, new JsonResult("Error al enviar el correo."));
        }
    }
}
