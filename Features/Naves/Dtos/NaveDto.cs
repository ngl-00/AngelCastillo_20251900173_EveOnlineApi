namespace AngelCastillo_20251900173_EveOnlineApi.Features.Naves.Dtos;

public class NaveDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public bool Activo { get; set; }
}
