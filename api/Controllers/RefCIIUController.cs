using core.Contracts;
using core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

public class RefCIIUController : BaseApiController
{
    private readonly IUnitOfWork _unitOfWork;

    public RefCIIUController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
        => Ok(await _unitOfWork.Repository<RefCiiu>().GetAllAsync());

    [HttpGet("{pId}")]
    public async Task<IActionResult> ObtenerPorId(int pId)
        => Ok(await _unitOfWork.Repository<RefCiiu>().GetFirstOrDefaultAsync(pId));
}
