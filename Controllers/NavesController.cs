using AngelCastillo_20251900173_EveOnlineApi.Entities;
using AngelCastillo_20251900173_EveOnlineApi.Features.Naves.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AngelCastillo_20251900173_EveOnlineApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NavesController : ControllerBase
{
    private readonly INavesAppService _navesAppService;

    public NavesController(INavesAppService navesAppService)
    {
        _navesAppService = navesAppService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var data = await _navesAppService.ObtenerTodas();
        return Ok(data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _navesAppService.ObtenerPorId(id);
        if (data is null) return NotFound();
        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Nave nave)
    {
        var result = await _navesAppService.Agregar(nave);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> Put([FromBody] Nave nave)
    {
        var result = await _navesAppService.Actualizar(nave);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _navesAppService.Eliminar(id);
        if (!result.Success) return NotFound(result);
        return Ok(result);
    }
}
