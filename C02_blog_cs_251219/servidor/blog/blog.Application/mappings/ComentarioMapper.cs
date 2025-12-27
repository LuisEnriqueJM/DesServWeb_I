using blog.Application.dto.request;
using blog.Application.dto.response;
using blog.Domain.Models;

namespace blog.Application.Mappings;

public class ComentarioMapper
{
    public Comentario ToDomain(ComentarioRequest req)
    {
        return Comentario.Crear(req.IdBlog, req.IdUsuario, req.Contenido);
    }

    public ComentarioResponse ToResponse(Comentario domain)
    {
        return new ComentarioResponse
        {
            Id = domain.Id ?? 0,
            IdBlog = domain.IdBlog,
            IdUsuario = domain.IdUsuario,
            Contenido = domain.Contenido,
            FechaCreacion = domain.FechaCreacion,
            FechaActualizacion = domain.FechaActualizacion,
            Activo = domain.Activo
        };
    }
}
