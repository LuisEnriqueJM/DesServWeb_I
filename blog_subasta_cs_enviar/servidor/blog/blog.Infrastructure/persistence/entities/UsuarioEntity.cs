using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace blog.Infrastructure.Persistence.Entities;

[Table("usuarios")]
public class UsuarioEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("nombre")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Column("documento")]
    public string? Documento { get; set; }

    [Column("documento_numero")]
    public string? DocumentoNumero { get; set; }

    [Column("direccion")]
    public string? Direccion { get; set; }

    [Column("telefono")]
    public string? Telefono { get; set; }

    [Column("email")]
    public string? Email { get; set; }

    [Column("login")]
    public string? Login { get; set; }

    [Column("clave")]
    public string? Clave { get; set; }

    [Required]
    [Column("fecha_creacion")]
    public DateTime FechaCreacion { get; set; }

    [Required]
    [Column("fecha_actualizacion")]
    public DateTime FechaActualizacion { get; set; }

    [Required]
    [Column("activo")]
    public short Activo { get; set; }

    public ICollection<UsuarioRolEntity> UsuariosRoles { get; set; } = new List<UsuarioRolEntity>();
    public ICollection<BlogEntity> Blogs { get; set; } = new List<BlogEntity>();
    public ICollection<ComentarioEntity> Comentarios { get; set; } = new List<ComentarioEntity>();
    public ICollection<LikeEntity> Likes { get; set; } = new List<LikeEntity>();
}
