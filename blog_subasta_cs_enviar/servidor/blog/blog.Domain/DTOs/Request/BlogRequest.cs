using System.ComponentModel.DataAnnotations;

namespace blog.Domain.DTOs.Request;

public class BlogRequest
{
    [Required(ErrorMessage = "El ID de usuario es obligatorio")]
    public int IdUsuario { get; set; }

    [Required(ErrorMessage = "El ID de categoría es obligatorio")]
    public int IdCategoria { get; set; }

    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(200, ErrorMessage = "El título no puede exceder 200 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El contenido es obligatorio")]
    public string Contenido { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "La URL de la imagen no puede exceder 500 caracteres")]
    public string? UrlImagen { get; set; }
}
