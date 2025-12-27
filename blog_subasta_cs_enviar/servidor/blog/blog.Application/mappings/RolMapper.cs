using blog.Application.dto.request;
using blog.Application.dto.response;
using blog.Domain.Models;

namespace blog.Application.Mappings;

public class RolMapper
{
    public Rol ToDomain(RolRequest req)
    {
        return Rol.Crear(req.Nombre, req.Descripcion);
    }

    public RolResponse ToResponse(Rol domain)
    {
        return new RolResponse
        {
            Id = domain.Id ?? 0,
            Nombre = domain.Nombre,
            Descripcion = domain.Descripcion,
            FechaCreacion = domain.FechaCreacion,
            FechaActualizacion = domain.FechaActualizacion,
            Activo = domain.Activo
        };
    }
}
