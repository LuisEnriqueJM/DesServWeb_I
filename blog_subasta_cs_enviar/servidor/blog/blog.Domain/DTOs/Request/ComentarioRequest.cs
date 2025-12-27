using System.ComponentModel.DataAnnotations;

namespace blog.Domain.DTOs.Request;

public class ComentarioRequest
{
    [Required(ErrorMessage = "El ID del blog es obligatorio")]
    public int IdBlog { get; set; }

    [Required(ErrorMessage = "El ID de usuario es obligatorio")]
    public int IdUsuario { get; set; }

    [Required(ErrorMessage = "El contenido es obligatorio")]
    [StringLength(1000, ErrorMessage = "El contenido no puede exceder 1000 caracteres")]
    public string Contenido { get; set; } = string.Empty;
}
