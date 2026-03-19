using AngelCastillo_20251900173_EveOnlineApi.Entities;

namespace AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Interfaces;

public interface ICategoriasRepository
{
    Task<List<Categoria>> ObtenerTodas();
    Task<Categoria?> ObtenerPorId(int id);
    Task<Categoria> Agregar(Categoria categoria);
}
