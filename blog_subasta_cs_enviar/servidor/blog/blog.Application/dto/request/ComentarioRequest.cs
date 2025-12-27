namespace blog.Application.dto.request;

public class ComentarioRequest
{
    public int IdBlog { get; set; }
    public int IdUsuario { get; set; }
    public string Contenido { get; set; } = string.Empty;
}
