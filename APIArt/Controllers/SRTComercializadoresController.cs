using APIArt.Controllers;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Vms;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.SRTComercializadores.Commands.Create;
using ArtApiGestionIntegral.logic.Features.SRTComercializadores.Commands.Delete;
using ArtApiGestionIntegral.logic.Features.SRTComercializadores.Commands.Update;
using ArtApiGestionIntegral.logic.Features.SRTComercializadores.Queries.GetAll;
using ArtApiGestionIntegral.logic.Features.SRTComercializadores.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace ArtApiGestionIntegral.Controllers;

public class SRTComercializadoresController : BaseApiController
{
    private readonly IMediator _mediator;

    public SRTComercializadoresController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SRTComercializadorVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync([FromQuery] SRTComercializadoresGetAllQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}", Name = "GetComercializadorById")]
    public async Task<ActionResult<SRTComercializadorVm>> GetByIdAsync(int id)
    {
        var ret = await _mediator.Send(new SRTComercializadorGetByIdQuery(id));

        return Ok(ret);
    }

    [HttpPost]
    [ProducesResponseType(typeof(SRTComercializadorVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync([FromBody] SRTComercializadorCreateCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetComercializadorById", new { id = result.Interno }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(SRTComercializadorVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] SRTComercializadorUpdateCommand command)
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
        var command = new SRTComercializadorDeleteCommand(id);
        await _mediator.Send(command);

        return NoContent();
    }
}
