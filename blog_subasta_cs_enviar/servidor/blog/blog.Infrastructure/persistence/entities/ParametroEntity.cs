using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace blog.Infrastructure.Persistence.Entities;

[Table("parametros")]
public class ParametroEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("categoria")]
    public string Categoria { get; set; } = string.Empty;

    [Required]
    [Column("codigo")]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [Column("valor")]
    public string Valor { get; set; } = string.Empty;

    [Required]
    [Column("orden")]
    public int Orden { get; set; }

    [Column("descripcion")]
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
}
