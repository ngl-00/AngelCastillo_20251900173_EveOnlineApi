using AngelCastillo_20251900173_EveOnlineApi.Commons.Models;
using AngelCastillo_20251900173_EveOnlineApi.Entities;

namespace AngelCastillo_20251900173_EveOnlineApi.Features.Naves.DomainServices;

public class NavesDomainService
{
    public ApiResponse Validar(Nave nave)
    {
        if (string.IsNullOrWhiteSpace(nave.Nombre))
        {
            return new ApiResponse
            {
                Success = false,
                Message = "El nombre de la nave es requerido"
            };
        }

        if (string.IsNullOrWhiteSpace(nave.Descripcion))
        {
            return new ApiResponse
            {
                Success = false,
                Message = "La descripción de la nave es requerida"
            };
        }

        if (nave.CategoriaId <= 0)
        {
            return new ApiResponse
            {
                Success = false,
                Message = "La categoría es requerida"
            };
        }

        return new ApiResponse
        {
            Success = true,
            Message = "Validación correcta"
        };
    }
}
