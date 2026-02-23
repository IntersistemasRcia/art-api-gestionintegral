using APIArt.Controllers;
using Microsoft.AspNetCore.Mvc;
using padron.Models;
using padron.Services;

namespace ArtApiGestionIntegral.Controllers;

public class ArcaController : BaseApiController
{
    private readonly GetPersonaService _getPersonaService;

    public ArcaController(GetPersonaService getPersonaService)
    {
        _getPersonaService = getPersonaService;
    }

    [HttpGet("ConsultaPadron")]
    [ProducesResponseType(typeof(Persona), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConsultaPadronAsync([FromQuery] long CUIL)
    {
        var result = await _getPersonaService.GetPersonaAsync(ServicioEnum.ws_sr_padron_a13, CUIL);

        return Ok(result);
    }
}
