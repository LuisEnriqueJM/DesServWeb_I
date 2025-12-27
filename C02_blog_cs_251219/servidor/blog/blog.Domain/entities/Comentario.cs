namespace blog.Domain.entities;

public class Comentario
{
    public int Id { get; set; }
    public int IdBlog { get; set; }
    public int IdUsuario { get; set; }
    public string Contenido { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public DateTime FechaActualizacion { get; set; } = DateTime.Now;
    public short Activo { get; set; } = 1;

    public virtual Blog Blog { get; set; } = null!;
    public virtual Usuario Usuario { get; set; } = null!;
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
}
