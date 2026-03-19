using AngelCastillo_20251900173_EveOnlineApi.Commons.Models;
using AngelCastillo_20251900173_EveOnlineApi.Entities;
using AngelCastillo_20251900173_EveOnlineApi.Features.Naves.DomainServices;
using AngelCastillo_20251900173_EveOnlineApi.Features.Naves.Dtos;
using AngelCastillo_20251900173_EveOnlineApi.Features.Naves.Interfaces;
using AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Interfaces;

namespace AngelCastillo_20251900173_EveOnlineApi.Features.Naves.AppServices;

public class NavesAppService : INavesAppService
{
    private readonly INavesRepository _navesRepository;
    private readonly ICategoriasRepository _categoriasRepository;
    private readonly NavesDomainService _navesDomainService;

    public NavesAppService(INavesRepository navesRepository, ICategoriasRepository categoriasRepository, NavesDomainService navesDomainService)
    {
        _navesRepository = navesRepository;
        _categoriasRepository = categoriasRepository;
        _navesDomainService = navesDomainService;
    }

    public async Task<List<NaveDto>> ObtenerTodas()
    {
        var naves = await _navesRepository.ObtenerTodas();

        return naves.Select(x => new NaveDto
        {
            Id = x.Id,
            Nombre = x.Nombre,
            Descripcion = x.Descripcion,
            Categoria = x.Categoria?.Nombre ?? string.Empty,
            Activo = x.Activo
        }).ToList();
    }

    public async Task<NaveDto?> ObtenerPorId(int id)
    {
        var nave = await _navesRepository.ObtenerPorId(id);
        if (nave is null) return null;

        return new NaveDto
        {
            Id = nave.Id,
            Nombre = nave.Nombre,
            Descripcion = nave.Descripcion,
            Categoria = nave.Categoria?.Nombre ?? string.Empty,
            Activo = nave.Activo
        };
    }

    public async Task<ApiResponse> Agregar(Nave nave)
    {
        var validacion = _navesDomainService.Validar(nave);
        if (!validacion.Success) return validacion;

        var categoria = await _categoriasRepository.ObtenerPorId(nave.CategoriaId);
        if (categoria is null)
        {
            return new ApiResponse
            {
                Success = false,
                Message = "La categoría no existe"
            };
        }

        nave.Activo = true;
        var creada = await _navesRepository.Agregar(nave);

        return new ApiResponse
        {
            Success = true,
            Message = "Nave agregada correctamente",
            Data = creada
        };
    }

    public async Task<ApiResponse> Actualizar(Nave nave)
    {
        var validacion = _navesDomainService.Validar(nave);
        if (!validacion.Success) return validacion;

        var categoria = await _categoriasRepository.ObtenerPorId(nave.CategoriaId);
        if (categoria is null)
        {
            return new ApiResponse
            {
                Success = false,
                Message = "La categoría no existe"
            };
        }

        var actualizada = await _navesRepository.Actualizar(nave);
        if (actualizada is null)
        {
            return new ApiResponse
            {
                Success = false,
                Message = "La nave no existe"
            };
        }

        return new ApiResponse
        {
            Success = true,
            Message = "Nave actualizada correctamente",
            Data = actualizada
        };
    }

    public async Task<ApiResponse> Eliminar(int id)
    {
        var eliminado = await _navesRepository.Eliminar(id);
        if (!eliminado)
        {
            return new ApiResponse
            {
                Success = false,
                Message = "La nave no existe"
            };
        }

        return new ApiResponse
        {
            Success = true,
            Message = "Nave eliminada correctamente"
        };
    }
}
