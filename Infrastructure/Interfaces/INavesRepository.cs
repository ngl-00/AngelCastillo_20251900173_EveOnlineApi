using AngelCastillo_20251900173_EveOnlineApi.Entities;

namespace AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Interfaces;

public interface INavesRepository
{
    Task<List<Nave>> ObtenerTodas();
    Task<Nave?> ObtenerPorId(int id);
    Task<Nave> Agregar(Nave nave);
    Task<Nave?> Actualizar(Nave nave);
    Task<bool> Eliminar(int id);
}
