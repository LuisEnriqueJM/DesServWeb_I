namespace blog.Application.dto.request;

public class LikeRequest
{
    public int IdUsuario { get; set; }
    public int? IdBlog { get; set; }
    public int? IdComentario { get; set; }
    public string Tipo { get; set; } = string.Empty;
}
