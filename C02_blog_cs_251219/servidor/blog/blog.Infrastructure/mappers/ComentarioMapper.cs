using blog.Domain.Models;
using blog.Infrastructure.Persistence.Entities;

namespace blog.Infrastructure.Mappers;

public class ComentarioMapper
{
    private readonly UsuarioMapper _usuarioMapper;
    private readonly BlogMapper _blogMapper;

    public ComentarioMapper(UsuarioMapper usuarioMapper, BlogMapper blogMapper)
    {
        _usuarioMapper = usuarioMapper;
        _blogMapper = blogMapper;
    }

    public Comentario ToDomain(ComentarioEntity entity)
    {
        if (entity == null) return null!;

        var comentario = new Comentario(
            entity.Id,
            entity.IdBlog,
            entity.IdUsuario,
            entity.Contenido,
            entity.FechaCreacion,
            entity.FechaActualizacion,
            entity.Activo == 1
        );

        // Map nested entities if they were loaded
        if (entity.Usuario != null)
        {
            comentario.Usuario = _usuarioMapper.ToDomain(entity.Usuario);
        }

        if (entity.Blog != null)
        {
            comentario.Blog = _blogMapper.ToDomain(entity.Blog);
        }

        return comentario;
    }

    public ComentarioEntity ToEntity(Comentario domain)
    {
        if (domain == null) return null!;
        return new ComentarioEntity
        {
            Id = domain.Id ?? 0,
            IdBlog = domain.IdBlog,
            IdUsuario = domain.IdUsuario,
            Contenido = domain.Contenido,
            FechaCreacion = domain.FechaCreacion,
            FechaActualizacion = domain.FechaActualizacion,
            Activo = (short)(domain.Activo ? 1 : 0)
        };
    }
}
