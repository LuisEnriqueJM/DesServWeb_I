using blog.Application.dto.request;
using blog.Application.dto.response;
using blog.Domain.Models;

namespace blog.Application.Mappings;

public class TagMapper
{
    public Tag ToDomain(TagRequest req)
    {
        return Tag.Crear(req.Nombre, req.Descripcion);
    }

    public TagResponse ToResponse(Tag domain)
    {
        return new TagResponse
        {
            Id = domain.Id ?? 0,
            Nombre = domain.Nombre,
            Descripcion = domain.Descripcion,
            FechaCreacion = domain.FechaCreacion,
            FechaActualizacion = domain.FechaActualizacion,
            Activo = domain.Activo
        };
    }
}
