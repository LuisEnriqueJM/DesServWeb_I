using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace blog.Infrastructure.Persistence.Entities;

[Table("likes")]
public class LikeEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("id_blog")]
    public int? IdBlog { get; set; }

    [Column("id_comentario")]
    public int? IdComentario { get; set; }

    [Required]
    [Column("tipo")]
    [StringLength(20)]
    public string Tipo { get; set; } = string.Empty;

    [Required]
    [Column("fecha_creacion")]
    public DateTime FechaCreacion { get; set; }

    [Required]
    [Column("fecha_actualizacion")]
    public DateTime FechaActualizacion { get; set; }

    [Required]
    [Column("activo")]
    public short Activo { get; set; }

    public virtual UsuarioEntity Usuario { get; set; } = null!;
    public virtual BlogEntity? Blog { get; set; }
    public virtual ComentarioEntity? Comentario { get; set; }
}
