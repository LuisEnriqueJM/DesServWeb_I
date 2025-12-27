using blog.Domain.Models;
using blog.Infrastructure.Persistence.Entities;

namespace blog.Infrastructure.Mappers;

public class RolMapper
{
    public Rol ToDomain(RolEntity entity)
    {
        if (entity == null) return null!;

        return new Rol(
            entity.Id,
            entity.Nombre,
            entity.Descripcion,
            entity.FechaCreacion,
            entity.FechaActualizacion,
            entity.Activo == 1
        );
    }

    public RolEntity ToEntity(Rol domain)
    {
        if (domain == null) return null!;
        return new RolEntity
        {
            Id = domain.Id ?? 0,
            Nombre = domain.Nombre,
            Descripcion = domain.Descripcion,
            FechaCreacion = domain.FechaCreacion,
            FechaActualizacion = domain.FechaActualizacion,
            Activo = (short)(domain.Activo ? 1 : 0)
        };
    }
}
