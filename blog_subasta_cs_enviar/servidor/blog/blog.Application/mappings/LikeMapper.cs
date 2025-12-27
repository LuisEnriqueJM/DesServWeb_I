using blog.Application.dto.request;
using blog.Application.dto.response;
using blog.Domain.Models;

namespace blog.Application.Mappings;

public class LikeMapper
{
    public Like ToDomain(LikeRequest req)
    {
        return Like.Crear(req.IdUsuario, req.IdBlog, req.IdComentario, req.Tipo);
    }

    public LikeResponse ToResponse(Like domain)
    {
        return new LikeResponse
        {
            Id = domain.Id ?? 0,
            IdUsuario = domain.IdUsuario,
            IdBlog = domain.IdBlog,
            IdComentario = domain.IdComentario,
            Tipo = domain.Tipo,
            FechaCreacion = domain.FechaCreacion,
            FechaActualizacion = domain.FechaActualizacion,
            Activo = domain.Activo
        };
    }
}
