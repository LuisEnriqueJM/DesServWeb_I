using blog.Domain.Models;
using blog.Infrastructure.Persistence.Entities;

namespace blog.Infrastructure.Mappers;

public class ParametroMapper
{
    public Parametro ToDomain(ParametroEntity entity)
    {
        if (entity == null) return null!;

        return new Parametro(
            entity.Id,
            entity.Categoria,
            entity.Codigo,
            entity.Valor,
            entity.Orden,
            entity.Descripcion,
            entity.FechaCreacion,
            entity.FechaActualizacion,
            entity.Activo == 1
        );
    }

    public ParametroEntity ToEntity(Parametro domain)
    {
        if (domain == null) return null!;
        return new ParametroEntity
        {
            Id = domain.Id ?? 0,
            Categoria = domain.Categoria,
            Codigo = domain.Codigo,
            Valor = domain.Valor,
            Orden = domain.Orden,
            Descripcion = domain.Descripcion,
            FechaCreacion = domain.FechaCreacion,
            FechaActualizacion = domain.FechaActualizacion,
            Activo = (short)(domain.Activo ? 1 : 0)
        };
    }
}
