using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace blog.Infrastructure.Persistence.Entities;

[Table("blogs")]
public class BlogEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("id_usuario")]
    [ForeignKey("Usuario")]
    public int IdUsuario { get; set; }

    [Required]
    [Column("id_categoria")]
    [ForeignKey("Categoria")]
    public int IdCategoria { get; set; }

    [Required]
    [Column("titulo")]
    [StringLength(200)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    [Column("contenido", TypeName = "text")]
    public string Contenido { get; set; } = string.Empty;

    [Column("url_imagen")]
    [StringLength(500)]
    public string? UrlImagen { get; set; }

    [Required]
    [Column("fecha_creacion")]
    public DateTime FechaCreacion { get; set; }

    [Required]
    [Column("fecha_actualizacion")]
    public DateTime FechaActualizacion { get; set; }

    [Required]
    [Column("activo")]
    public short Activo { get; set; }

    // Relaciones
    public virtual UsuarioEntity Usuario { get; set; } = null!;
    public virtual CategoriaEntity Categoria { get; set; } = null!;
}
