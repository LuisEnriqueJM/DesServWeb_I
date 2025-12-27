using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Exceptions;
using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Domain.Services.Interfaces;

namespace blog.Domain.Services.Implementation;

public class ParametroDomainService : IParametroDomainService
{
    private readonly IParametroRepositoryPort _parametroRepositoryPort;

    public ParametroDomainService(IParametroRepositoryPort parametroRepositoryPort)
    {
        _parametroRepositoryPort = parametroRepositoryPort;
    }

    public async Task<ParametroResponse> CreateParametroAsync(ParametroRequest request)
    {
        var parametro = Parametro.Crear(request.Categoria, request.Codigo, request.Valor, request.Orden, request.Descripcion);
        var savedParametro = await _parametroRepositoryPort.SaveAsync(parametro);
        return MapToResponse(savedParametro);
    }

    public async Task<ParametroResponse> UpdateParametroAsync(int id, ParametroRequest request)
    {
        var parametro = await _parametroRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Parametro", "id", id);

        parametro.Actualizar(request.Valor, request.Orden, request.Descripcion);

        var updatedParametro = await _parametroRepositoryPort.SaveAsync(parametro);
        return MapToResponse(updatedParametro);
    }

    public async Task<ParametroResponse> GetParametroByIdAsync(int id)
    {
        var parametro = await _parametroRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Parametro", "id", id);

        return MapToResponse(parametro);
    }

    public async Task<IEnumerable<ParametroResponse>> GetAllParametrosAsync()
    {
        var parametros = await _parametroRepositoryPort.FindAllAsync();
        return parametros.Select(MapToResponse);
    }

    public async Task<IEnumerable<ParametroResponse>> GetAllActiveParametrosAsync()
    {
        var parametros = await _parametroRepositoryPort.FindAllActiveAsync();
        return parametros.Select(MapToResponse);
    }

    public async Task DeleteParametroAsync(int id)
    {
        if (!await _parametroRepositoryPort.ExistsByIdAsync(id))
        {
            throw new ResourceNotFoundException("Parametro", "id", id);
        }

        await _parametroRepositoryPort.DeleteByIdAsync(id);
    }

    private static ParametroResponse MapToResponse(Parametro parametro)
    {
        return new ParametroResponse
        {
            Id = parametro.Id ?? 0,
            Categoria = parametro.Categoria,
            Codigo = parametro.Codigo,
            Valor = parametro.Valor,
            Orden = parametro.Orden,
            Descripcion = parametro.Descripcion,
            FechaCreacion = parametro.FechaCreacion,
            FechaActualizacion = parametro.FechaActualizacion,
            Activo = parametro.Activo
        };
    }
}
