using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.Notificaciones.Specs;
using core.Models;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

public class NotificacionesController : BaseApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public NotificacionesController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync(int? moduloId)
    {
        var spec = new NotificacionesSpec(moduloId);

        var notificaciones = await _unitOfWork.Repository<Notificacion>().GetAllAsync(spec);
        return Ok(notificaciones);

    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var spec = new NotificacionesSpec(id);
        var ret = await _unitOfWork.Repository<Notificacion>().GetFirstOrDefaultAsync(spec);
        if (ret == null)
        {
            throw new BadRequestException("Notificación no encontrada");
        }

        return Ok(ret);
    }
}
