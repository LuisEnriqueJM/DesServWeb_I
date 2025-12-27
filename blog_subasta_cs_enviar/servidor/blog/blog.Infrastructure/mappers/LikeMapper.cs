using blog.Domain.Models;
using blog.Infrastructure.Persistence.Entities;

namespace blog.Infrastructure.Mappers;

public class LikeMapper
{
    public Like ToDomain(LikeEntity entity)
    {
        if (entity == null) return null!;

        return new Like(
            entity.Id,
            entity.IdUsuario,
            entity.IdBlog,
            entity.IdComentario,
            entity.Tipo,
            entity.FechaCreacion,
            entity.FechaActualizacion,
            entity.Activo == 1
        );
    }

    public LikeEntity ToEntity(Like domain)
    {
        if (domain == null) return null!;
        return new LikeEntity
        {
            Id = domain.Id ?? 0,
            IdUsuario = domain.IdUsuario,
            IdBlog = domain.IdBlog,
            IdComentario = domain.IdComentario,
            Tipo = domain.Tipo,
            FechaCreacion = domain.FechaCreacion,
            FechaActualizacion = domain.FechaActualizacion,
            Activo = (short)(domain.Activo ? 1 : 0)
        };
    }
}
