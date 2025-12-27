namespace blog.Domain.DTOs.Request;

public record LoginRequest
{
    public string Login { get; init; } = string.Empty;
    public string Clave { get; init; } = string.Empty;
}
