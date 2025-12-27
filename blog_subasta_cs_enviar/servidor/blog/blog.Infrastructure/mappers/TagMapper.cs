using blog.Domain.Models;
using blog.Infrastructure.Persistence.Entities;

namespace blog.Infrastructure.Mappers;

public class TagMapper
{
    public Tag ToDomain(TagEntity entity)
    {
        if (entity == null) return null!;

        return new Tag(
            entity.Id,
            entity.Nombre,
            entity.Descripcion,
            entity.FechaCreacion,
            entity.FechaActualizacion,
            entity.Activo == 1
        );
    }

    public TagEntity ToEntity(Tag domain)
    {
        if (domain == null) return null!;
        return new TagEntity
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
