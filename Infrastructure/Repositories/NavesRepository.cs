using AngelCastillo_20251900173_EveOnlineApi.Entities;
using AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Databases;
using AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Repositories;

public class NavesRepository : INavesRepository
{
    private readonly EveOnlineDbContext _context;

    public NavesRepository(EveOnlineDbContext context)
    {
        _context = context;
    }

    public async Task<List<Nave>> ObtenerTodas()
    {
        return await _context.Naves.Include(x => x.Categoria).ToListAsync();
    }

    public async Task<Nave?> ObtenerPorId(int id)
    {
        return await _context.Naves.Include(x => x.Categoria).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Nave> Agregar(Nave nave)
    {
        _context.Naves.Add(nave);
        await _context.SaveChangesAsync();
        return nave;
    }

    public async Task<Nave?> Actualizar(Nave nave)
    {
        var actual = await _context.Naves.FirstOrDefaultAsync(x => x.Id == nave.Id);
        if (actual is null) return null;

        actual.Nombre = nave.Nombre;
        actual.Descripcion = nave.Descripcion;
        actual.CategoriaId = nave.CategoriaId;
        actual.Activo = nave.Activo;

        await _context.SaveChangesAsync();
        return actual;
    }

    public async Task<bool> Eliminar(int id)
    {
        var nave = await _context.Naves.FirstOrDefaultAsync(x => x.Id == id);
        if (nave is null) return false;

        _context.Naves.Remove(nave);
        await _context.SaveChangesAsync();
        return true;
    }
}
