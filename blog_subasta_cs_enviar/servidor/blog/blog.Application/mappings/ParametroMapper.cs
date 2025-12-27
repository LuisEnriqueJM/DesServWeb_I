using blog.Application.dto.request;
using blog.Application.dto.response;
using blog.Domain.Models;

namespace blog.Application.Mappings;

public class ParametroMapper
{
    public Parametro ToDomain(ParametroRequest req)
    {
        return Parametro.Crear(req.Categoria, req.Codigo, req.Valor, req.Orden, req.Descripcion);
    }

    public ParametroResponse ToResponse(Parametro domain)
    {
        return new ParametroResponse
        {
            Id = domain.Id ?? 0,
            Categoria = domain.Categoria,
            Codigo = domain.Codigo,
            Valor = domain.Valor,
            Orden = domain.Orden,
            Descripcion = domain.Descripcion,
            FechaCreacion = domain.FechaCreacion,
            FechaActualizacion = domain.FechaActualizacion,
            Activo = domain.Activo
        };
    }
}
