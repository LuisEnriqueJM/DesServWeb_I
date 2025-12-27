namespace blog.Domain.DTOs.Response;

public record LoginResponse
{
    public string Token { get; init; } = string.Empty;
    public UsuarioAuthDto Usuario { get; init; } = new();
}

public record UsuarioAuthDto
{
    public int Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Login { get; init; } = string.Empty;
    public List<string> Roles { get; init; } = new();
}
