using AngelCastillo_20251900173_EveOnlineApi.Commons.Models;
using AngelCastillo_20251900173_EveOnlineApi.Entities;
using AngelCastillo_20251900173_EveOnlineApi.Features.Naves.Dtos;

namespace AngelCastillo_20251900173_EveOnlineApi.Features.Naves.Interfaces;

public interface INavesAppService
{
    Task<List<NaveDto>> ObtenerTodas();
    Task<NaveDto?> ObtenerPorId(int id);
    Task<ApiResponse> Agregar(Nave nave);
    Task<ApiResponse> Actualizar(Nave nave);
    Task<ApiResponse> Eliminar(int id);
}
