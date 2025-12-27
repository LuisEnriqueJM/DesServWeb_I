namespace blog.Application.dto.response;

public class LikeResponse
{
    public int Id { get; set; }
    public int IdUsuario { get; set; }
    public int? IdBlog { get; set; }
    public int? IdComentario { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public bool Activo { get; set; }
}
