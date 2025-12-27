namespace blog.Application.dto.request;

public class ParametroRequest
{
    public string Categoria { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string Valor { get; set; } = string.Empty;
    public int Orden { get; set; }
    public string? Descripcion { get; set; }
}
