using blog.Domain.Models;
using blog.Infrastructure.Persistence.Entities;

namespace blog.Infrastructure.Mappers;

public class UsuarioMapper
{
    private readonly RolMapper _rolMapper;

    public UsuarioMapper(RolMapper rolMapper)
    {
        _rolMapper = rolMapper;
    }

    public Usuario ToDomain(UsuarioEntity entity)
    {
        if (entity == null) return null!;

        var usuario = new Usuario(
            entity.Id,
            entity.Nombre,
            entity.Documento,
            entity.DocumentoNumero,
            entity.Direccion,
            entity.Telefono,
            entity.Email,
            entity.Login,
            entity.Clave,
            entity.FechaCreacion,
            entity.FechaActualizacion,
            entity.Activo == 1
        );

        // Map roles if they were loaded
        if (entity.UsuariosRoles != null && entity.UsuariosRoles.Any())
        {
            usuario.Roles = entity.UsuariosRoles
                .Where(ur => ur.Rol != null)
                .Select(ur => _rolMapper.ToDomain(ur.Rol))
                .ToList();
        }

        return usuario;
    }

    public UsuarioEntity ToEntity(Usuario domain)
    {
        if (domain == null) return null!;
        return new UsuarioEntity
        {
            Id = domain.Id ?? 0,
            Nombre = domain.Nombre,
            Documento = domain.Documento,
            DocumentoNumero = domain.DocumentoNumero,
            Direccion = domain.Direccion,
            Telefono = domain.Telefono,
            Email = domain.Email,
            Login = domain.Login,
            Clave = domain.Clave,
            FechaCreacion = domain.FechaCreacion,
            FechaActualizacion = domain.FechaActualizacion,
            Activo = (short)(domain.Activo ? 1 : 0)
        };
    }
}
