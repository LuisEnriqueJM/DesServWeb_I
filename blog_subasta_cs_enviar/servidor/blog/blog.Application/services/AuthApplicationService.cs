using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Port.In;
using blog.Domain.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace blog.Application.Services;

public class AuthApplicationService : IAuthUseCase
{
    private readonly IAuthDomainService _authDomainService;
    private readonly IConfiguration _configuration;

    public AuthApplicationService(
        IAuthDomainService authDomainService,
        IConfiguration configuration)
    {
        _authDomainService = authDomainService;
        _configuration = configuration;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        // Validar credenciales usando el servicio de dominio
        var usuario = await _authDomainService.ValidarCredenciales(request.Login, request.Clave);

        // Obtener roles del usuario
        var roles = usuario.Roles?.Select(r => r.Nombre.ToLower()).ToList() ?? new List<string>();

        // Si el usuario no tiene roles, asignar rol USER por defecto
        if (!roles.Any())
        {
            roles.Add("user");
        }

        // Generar token JWT con los roles
        var token = GenerarToken(usuario, roles);

        // Construir respuesta
        return new LoginResponse
        {
            Token = token,
            Usuario = new UsuarioAuthDto
            {
                Id = usuario.Id ?? 0,
                Nombre = usuario.Nombre,
                Email = usuario.Email ?? string.Empty,
                Login = usuario.Login ?? string.Empty,
                Roles = roles
            }
        };
    }

    private string GenerarToken(Domain.Models.Usuario usuario, List<string> roles)
    {
        var secretKey = _configuration["Jwt:SecretKey"] ?? "MiClaveSecretaSuperSegura12345678901234567890";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString() ?? "0"),
            new Claim(ClaimTypes.Name, usuario.Login ?? string.Empty),
            new Claim(ClaimTypes.Email, usuario.Email ?? string.Empty),
            new Claim("Nombre", usuario.Nombre)
        };

        // Agregar roles como claims
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "BlogAPI",
            audience: _configuration["Jwt:Audience"] ?? "BlogClients",
            claims: claims,
            expires: DateTime.Now.AddHours(8),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
