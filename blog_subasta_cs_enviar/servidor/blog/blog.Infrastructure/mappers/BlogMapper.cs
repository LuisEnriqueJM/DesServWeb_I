using blog.Domain.Models;
using blog.Infrastructure.Persistence.Entities;

namespace blog.Infrastructure.Mappers;

public class BlogMapper
{
    private readonly UsuarioMapper _usuarioMapper;
    private readonly CategoriaMapper _categoriaMapper;

    public BlogMapper(UsuarioMapper usuarioMapper, CategoriaMapper categoriaMapper)
    {
        _usuarioMapper = usuarioMapper;
        _categoriaMapper = categoriaMapper;
    }

    public Blog ToDomain(BlogEntity entity)
    {
        if (entity == null) return null!;

        var blog = new Blog(
            entity.Id,
            entity.IdUsuario,
            entity.IdCategoria,
            entity.Titulo,
            entity.Contenido,
            entity.FechaCreacion,
            entity.FechaActualizacion,
            entity.Activo == 1,
            entity.UrlImagen
        );

        // Map nested entities if they were loaded
        if (entity.Usuario != null)
        {
            blog.Usuario = _usuarioMapper.ToDomain(entity.Usuario);
        }

        if (entity.Categoria != null)
        {
            blog.Categoria = _categoriaMapper.ToDomain(entity.Categoria);
        }

        return blog;
    }

    public BlogEntity ToEntity(Blog domain)
    {
        if (domain == null) return null!;
        return new BlogEntity
        {
            Id = domain.Id ?? 0,
            IdUsuario = domain.IdUsuario,
            IdCategoria = domain.IdCategoria,
            Titulo = domain.Titulo,
            Contenido = domain.Contenido,
            UrlImagen = domain.UrlImagen,
            FechaCreacion = domain.FechaCreacion,
            FechaActualizacion = domain.FechaActualizacion,
            Activo = (short)(domain.Activo ? 1 : 0)
        };
    }
}
