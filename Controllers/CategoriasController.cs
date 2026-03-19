using AngelCastillo_20251900173_EveOnlineApi.Entities;
using AngelCastillo_20251900173_EveOnlineApi.Features.Categorias.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AngelCastillo_20251900173_EveOnlineApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriasAppService _categoriasAppService;

    public CategoriasController(ICategoriasAppService categoriasAppService)
    {
        _categoriasAppService = categoriasAppService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var data = await _categoriasAppService.ObtenerTodas();
        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Categoria categoria)
    {
        var result = await _categoriasAppService.Agregar(categoria);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }
}
