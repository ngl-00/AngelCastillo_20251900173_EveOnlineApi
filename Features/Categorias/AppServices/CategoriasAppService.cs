using AngelCastillo_20251900173_EveOnlineApi.Commons.Models;
using AngelCastillo_20251900173_EveOnlineApi.Entities;
using AngelCastillo_20251900173_EveOnlineApi.Features.Categorias.DomainServices;
using AngelCastillo_20251900173_EveOnlineApi.Features.Categorias.Interfaces;
using AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Interfaces;

namespace AngelCastillo_20251900173_EveOnlineApi.Features.Categorias.AppServices;

public class CategoriasAppService : ICategoriasAppService
{
    private readonly ICategoriasRepository _categoriasRepository;
    private readonly CategoriasDomainService _categoriasDomainService;

    public CategoriasAppService(ICategoriasRepository categoriasRepository, CategoriasDomainService categoriasDomainService)
    {
        _categoriasRepository = categoriasRepository;
        _categoriasDomainService = categoriasDomainService;
    }

    public async Task<List<Categoria>> ObtenerTodas()
    {
        return await _categoriasRepository.ObtenerTodas();
    }

    public async Task<ApiResponse> Agregar(Categoria categoria)
    {
        var validacion = _categoriasDomainService.Validar(categoria);
        if (!validacion.Success) return validacion;

        categoria.Activo = true;
        var creada = await _categoriasRepository.Agregar(categoria);

        return new ApiResponse
        {
            Success = true,
            Message = "Categoría agregada correctamente",
            Data = creada
        };
    }
}
