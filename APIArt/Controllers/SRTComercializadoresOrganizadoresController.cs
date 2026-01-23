using APIArt.Controllers;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Commands.Create;
using ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Commands.Delete;
using ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Commands.Update;
using ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Queries.GetAll;
using ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ArtApiGestionIntegral.Controllers;

public class SRTComercializadoresOrganizadoresController : BaseApiController
{
    private readonly IMediator _mediator;

    public SRTComercializadoresOrganizadoresController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SRTComercializadorOrganizadorVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync([FromQuery] SRTComercializadoresOrganizadoresGetAllQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [ProducesResponseType(typeof(SRTComercializadorOrganizadorVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id}", Name = "GetComercializadorOrganizadorById")]
    public async Task<ActionResult<SRTComercializadorOrganizadorVm>> GetByIdAsync(int id)
    {
        var ret = await _mediator.Send(new SRTComercializadorOrganizadorGetByIdQuery(id));

        return Ok(ret);
    }

    [HttpPost]
    [ProducesResponseType(typeof(SRTComercializadorOrganizadorVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync([FromBody] SRTComercializadorOrganizadorCreateCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetComercializadorOrganizadorById", new { id = result.Interno }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(SRTComercializadorOrganizadorVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] SRTComercializadorOrganizadorUpdateCommand command)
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
        var command = new SRTComercializadorOrganizadorDeleteCommand(id);
        await _mediator.Send(command);

        return NoContent();
    }
}
