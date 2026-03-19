using AngelCastillo_20251900173_EveOnlineApi.Entities;
using AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Databases;
using AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Repositories;

public class CategoriasRepository : ICategoriasRepository
{
    private readonly EveOnlineDbContext _context;

    public CategoriasRepository(EveOnlineDbContext context)
    {
        _context = context;
    }

    public async Task<List<Categoria>> ObtenerTodas()
    {
        return await _context.Categorias.ToListAsync();
    }

    public async Task<Categoria?> ObtenerPorId(int id)
    {
        return await _context.Categorias.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Categoria> Agregar(Categoria categoria)
    {
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();
        return categoria;
    }
}
