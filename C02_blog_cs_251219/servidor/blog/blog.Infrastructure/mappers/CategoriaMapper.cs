using blog.Domain.Models;
using blog.Infrastructure.Persistence.Entities;

namespace blog.Infrastructure.Mappers;

public class CategoriaMapper
{
    public Categoria ToDomain(CategoriaEntity entity)
    {
        if (entity == null)
            return null!;

        return new Categoria(
            entity.Id,
            entity.Nombre,
            entity.Descripcion,
            entity.FechaCreacion,
            entity.FechaActualizacion,
            entity.Activo == 1
        );
    }

    public CategoriaEntity ToEntity(Categoria domain)
    {
        if (domain == null)
            return null!;

        return new CategoriaEntity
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
