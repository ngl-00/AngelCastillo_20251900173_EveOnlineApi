using AngelCastillo_20251900173_EveOnlineApi.Commons.Models;
using AngelCastillo_20251900173_EveOnlineApi.Entities;

namespace AngelCastillo_20251900173_EveOnlineApi.Features.Categorias.Interfaces;

public interface ICategoriasAppService
{
    Task<List<Categoria>> ObtenerTodas();
    Task<ApiResponse> Agregar(Categoria categoria);
}
