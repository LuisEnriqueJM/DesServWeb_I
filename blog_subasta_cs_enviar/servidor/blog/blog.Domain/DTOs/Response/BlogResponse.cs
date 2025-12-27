namespace blog.Domain.DTOs.Response;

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
    public UsuarioResponse? Usuario { get; set; }
    public CategoriaResponse? Categoria { get; set; }
}
