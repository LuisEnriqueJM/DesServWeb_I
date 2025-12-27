using System.ComponentModel.DataAnnotations;

namespace blog.Application.DTOs.Request;

public class CategoriaRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "La descripción no puede exceder 255 caracteres")]
    public string? Descripcion { get; set; }
}
