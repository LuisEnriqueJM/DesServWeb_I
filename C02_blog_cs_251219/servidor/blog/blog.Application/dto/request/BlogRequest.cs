namespace blog.Application.dto.request;

public class BlogRequest
{
    public int IdUsuario { get; set; }
    public int IdCategoria { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public string? UrlImagen { get; set; }
}
