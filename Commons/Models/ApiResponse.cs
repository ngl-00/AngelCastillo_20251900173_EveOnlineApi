namespace AngelCastillo_20251900173_EveOnlineApi.Commons.Models;

public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }
}
