using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace blog.Infrastructure.Persistence.Entities;

[Table("comentarios")]
public class ComentarioEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("id_blog")]
    [ForeignKey("Blog")]
    public int IdBlog { get; set; }

    [Required]
    [Column("id_usuario")]
    [ForeignKey("Usuario")]
    public int IdUsuario { get; set; }

    [Required]
    [Column("contenido")]
    public string Contenido { get; set; } = string.Empty;

    [Required]
    [Column("fecha_creacion")]
    public DateTime FechaCreacion { get; set; }

    [Required]
    [Column("fecha_actualizacion")]
    public DateTime FechaActualizacion { get; set; }

    [Required]
    [Column("activo")]
    public short Activo { get; set; }

    public virtual BlogEntity Blog { get; set; } = null!;
    public virtual UsuarioEntity Usuario { get; set; } = null!;

    public ICollection<LikeEntity> Likes { get; set; } = new List<LikeEntity>();
}
