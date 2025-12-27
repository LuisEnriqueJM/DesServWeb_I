namespace blog.Domain.entities;

public class Blog
{
    public int Id { get; set; }
    public int IdUsuario { get; set; }
    public int IdCategoria { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public string? UrlImagen { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public DateTime FechaActualizacion { get; set; } = DateTime.Now;
    public short Activo { get; set; } = 1;

    public virtual Usuario Usuario { get; set; } = null!;
    public virtual Categoria Categoria { get; set; } = null!;
    public virtual ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
    public virtual ICollection<BlogTag> BlogTags { get; set; } = new List<BlogTag>();
}
