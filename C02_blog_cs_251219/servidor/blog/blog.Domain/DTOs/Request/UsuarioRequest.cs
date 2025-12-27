using System.ComponentModel.DataAnnotations;

namespace blog.Domain.DTOs.Request;

public class UsuarioRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "El documento no puede exceder 50 caracteres")]
    public string? Documento { get; set; }

    [StringLength(20, ErrorMessage = "El número de documento no puede exceder 20 caracteres")]
    public string? DocumentoNumero { get; set; }

    [StringLength(200, ErrorMessage = "La dirección no puede exceder 200 caracteres")]
    public string? Direccion { get; set; }

    [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Email inválido")]
    [StringLength(100, ErrorMessage = "El email no puede exceder 100 caracteres")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "El login es obligatorio")]
    [StringLength(50, ErrorMessage = "El login no puede exceder 50 caracteres")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "La clave es obligatoria")]
    [MinLength(6, ErrorMessage = "La clave debe tener al menos 6 caracteres")]
    public string Clave { get; set; } = string.Empty;

    // Lista de IDs de roles a asignar al usuario
    public List<int> RoleIds { get; set; } = new();
}
