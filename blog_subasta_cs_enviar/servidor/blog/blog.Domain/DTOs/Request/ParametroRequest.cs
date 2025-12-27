using System.ComponentModel.DataAnnotations;

namespace blog.Domain.DTOs.Request;

public class ParametroRequest
{
    [Required(ErrorMessage = "La categoría es obligatoria")]
    [StringLength(50, ErrorMessage = "La categoría no puede exceder 50 caracteres")]
    public string Categoria { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código es obligatorio")]
    [StringLength(50, ErrorMessage = "El código no puede exceder 50 caracteres")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El valor es obligatorio")]
    [StringLength(255, ErrorMessage = "El valor no puede exceder 255 caracteres")]
    public string Valor { get; set; } = string.Empty;

    public int Orden { get; set; }

    [StringLength(255, ErrorMessage = "La descripción no puede exceder 255 caracteres")]
    public string? Descripcion { get; set; }
}
