using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Exceptions;
using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Domain.Services.Interfaces;

namespace blog.Domain.Services.Implementation;

public class AuthDomainService : IAuthDomainService
{
    private readonly IUsuarioRepositoryPort _usuarioRepositoryPort;

    public AuthDomainService(IUsuarioRepositoryPort usuarioRepositoryPort)
    {
        _usuarioRepositoryPort = usuarioRepositoryPort;
    }

    public async Task<Usuario> ValidarCredenciales(string login, string clave)
    {
        // Buscar usuario por login
        var usuario = await _usuarioRepositoryPort.FindByLoginAsync(login);

        if (usuario == null)
        {
            throw new BusinessException("Usuario o contraseña incorrectos");
        }

        // Verificar si el usuario está activo
        if (!usuario.Activo)
        {
            throw new BusinessException("Usuario inactivo");
        }

        // Validar contraseña usando BCrypt
        if (!BCrypt.Net.BCrypt.Verify(clave, usuario.Clave))
        {
            throw new BusinessException("Usuario o contraseña incorrectos");
        }

        return usuario;
    }
}
