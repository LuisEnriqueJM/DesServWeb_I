namespace blog.Application.dto.request;

public class UsuarioRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string? Documento { get; set; }
    public string? DocumentoNumero { get; set; }
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string Login { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
}
