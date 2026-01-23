using APIArt.Controllers;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Commands.Create;
using ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Commands.Delete;
using ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Commands.Update;
using ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Queries.GetAll;
using ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ArtApiGestionIntegral.Controllers;

public class SRTComercializadoresGOrganizadoresController : BaseApiController
{
    private readonly IMediator _mediator;

    public SRTComercializadoresGOrganizadoresController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SRTComercializadorGOrganizadorVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync([FromQuery] SRTComercializadoresGOrganizadoresGetAllQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [ProducesResponseType(typeof(SRTComercializadorGOrganizadorVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id}", Name = "GetComercializadorGOrganizadorById")]
    public async Task<ActionResult<SRTComercializadorGOrganizadorVm>> GetByIdAsync(int id)
    {
        var ret = await _mediator.Send(new SRTComercializadorGOrganizadorGetByIdQuery(id));

        return Ok(ret);
    }

    [HttpPost]
    [ProducesResponseType(typeof(SRTComercializadorGOrganizadorVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync([FromBody] SRTComercializadorGOrganizadorCreateCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetComercializadorGOrganizadorById", new { id = result.Interno }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(SRTComercializadorGOrganizadorVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] SRTComercializadorGOrganizadorUpdateCommand command)
    {
        command.Interno = id;
        return Ok(await _mediator.Send(command));
    }

    //[HttpPatch("{id}")]
    //[ProducesResponseType(typeof(IReadOnlyList<AfiliadoVm>), StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status400BadRequest)]
    //[ProducesResponseType(StatusCodes.Status404NotFound)]
    //public async Task<IActionResult> PatchAsync(int id, [FromBody] JsonPatchDocument<FormularioRAR> patchDoc)
    //{
    //    var command = new FormRARPatchCommand(id, patchDoc);
    //    return Ok(await _mediator.Send(command));
    //}

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var command = new SRTComercializadorGOrganizadorDeleteCommand(id);
        await _mediator.Send(command);

        return NoContent();
    }
}
