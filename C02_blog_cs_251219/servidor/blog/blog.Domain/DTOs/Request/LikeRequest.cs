using System.ComponentModel.DataAnnotations;

namespace blog.Domain.DTOs.Request;

public class LikeRequest
{
    [Required(ErrorMessage = "El ID de usuario es obligatorio")]
    public int IdUsuario { get; set; }

    public int? IdBlog { get; set; }

    public int? IdComentario { get; set; }

    [Required(ErrorMessage = "El tipo es obligatorio")]
    [StringLength(20, ErrorMessage = "El tipo no puede exceder 20 caracteres")]
    public string Tipo { get; set; } = string.Empty;
}
