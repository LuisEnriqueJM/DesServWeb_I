namespace blog.Application.dto.response;

public class BlogResponse
{
    public int Id { get; set; }
    public int IdUsuario { get; set; }
    public int IdCategoria { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public string? UrlImagen { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public bool Activo { get; set; }
}
