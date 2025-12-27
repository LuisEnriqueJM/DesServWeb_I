using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace blog.Infrastructure.Persistence.Entities;

[Table("categorias")]
public class CategoriaEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = string.Empty;

    [Column("descripcion")]
    [StringLength(255)]
    public string? Descripcion { get; set; }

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
    public ICollection<BlogEntity> Blogs { get; set; } = new List<BlogEntity>();
}
