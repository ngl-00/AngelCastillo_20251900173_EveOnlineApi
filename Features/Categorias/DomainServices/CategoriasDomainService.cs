using AngelCastillo_20251900173_EveOnlineApi.Commons.Models;
using AngelCastillo_20251900173_EveOnlineApi.Entities;

namespace AngelCastillo_20251900173_EveOnlineApi.Features.Categorias.DomainServices;

public class CategoriasDomainService
{
    public ApiResponse Validar(Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nombre))
        {
            return new ApiResponse
            {
                Success = false,
                Message = "El nombre de la categoría es requerido"
            };
        }

        return new ApiResponse
        {
            Success = true,
            Message = "Validación correcta"
        };
    }
}
