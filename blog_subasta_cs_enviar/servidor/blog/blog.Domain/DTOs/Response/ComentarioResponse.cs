namespace blog.Domain.DTOs.Response;

public class ComentarioResponse
{
    public int Id { get; set; }
    public int IdBlog { get; set; }
    public int IdUsuario { get; set; }
    public string Contenido { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public bool Activo { get; set; }
    public UsuarioResponse? Usuario { get; set; }
    public BlogResponse? Blog { get; set; }
}
