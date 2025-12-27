namespace blog.Domain.entities;

public class Like
{
    public int Id { get; set; }
    public int IdUsuario { get; set; }
    public int? IdBlog { get; set; }
    public int? IdComentario { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public DateTime FechaActualizacion { get; set; } = DateTime.Now;
    public short Activo { get; set; } = 1;

    public virtual Usuario Usuario { get; set; } = null!;
    public virtual Blog? Blog { get; set; }
    public virtual Comentario? Comentario { get; set; }
}
