namespace blog.Domain.entities;

public class BlogTag
{
    public int Id { get; set; }
    public int IdBlog { get; set; }
    public int IdTag { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public DateTime FechaActualizacion { get; set; } = DateTime.Now;
    public short Activo { get; set; } = 1;

    public virtual Blog Blog { get; set; } = null!;
    public virtual Tag Tag { get; set; } = null!;
}
