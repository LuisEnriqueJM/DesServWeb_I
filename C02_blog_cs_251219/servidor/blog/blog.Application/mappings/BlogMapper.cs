using blog.Application.dto.request;
using blog.Application.dto.response;
using blog.Domain.Models;

namespace blog.Application.Mappings;

public class BlogMapper
{
    public Blog ToDomain(BlogRequest req)
    {
        return Blog.Crear(req.IdUsuario, req.IdCategoria, req.Titulo, req.Contenido, req.UrlImagen);
    }

    public BlogResponse ToResponse(Blog domain)
    {
        return new BlogResponse
        {
            Id = domain.Id ?? 0,
            IdUsuario = domain.IdUsuario,
            IdCategoria = domain.IdCategoria,
            Titulo = domain.Titulo,
            Contenido = domain.Contenido,
            UrlImagen = domain.UrlImagen,
            FechaCreacion = domain.FechaCreacion,
            FechaActualizacion = domain.FechaActualizacion,
            Activo = domain.Activo
        };
    }
}
