using blog.Application.dto.request;
using blog.Application.dto.response;
using blog.Domain.Models;

namespace blog.Application.Mappings;

public class UsuarioMapper
{
    public Usuario ToDomain(UsuarioRequest req)
    {
        return Usuario.Crear(req.Nombre, req.Login, req.Clave);
    }

    public UsuarioResponse ToResponse(Usuario domain)
    {
        return new UsuarioResponse
        {
            Id = domain.Id ?? 0,
            Nombre = domain.Nombre,
            Documento = domain.Documento,
            DocumentoNumero = domain.DocumentoNumero,
            Direccion = domain.Direccion,
            Telefono = domain.Telefono,
            Email = domain.Email,
            Login = domain.Login,
            FechaCreacion = domain.FechaCreacion,
            FechaActualizacion = domain.FechaActualizacion,
            Activo = domain.Activo
        };
    }
}
