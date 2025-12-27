using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Exceptions;
using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Domain.Services.Interfaces;

namespace blog.Domain.Services.Implementation;

public class CategoriaDomainService : ICategoriaDomainService
{
    private readonly ICategoriaRepositoryPort _categoriaRepositoryPort;

    public CategoriaDomainService(ICategoriaRepositoryPort categoriaRepositoryPort)
    {
        _categoriaRepositoryPort = categoriaRepositoryPort;
    }

    public async Task<CategoriaResponse> CreateCategoriaAsync(CategoriaRequest request)
    {
        var categoria = Categoria.Crear(request.Nombre, request.Descripcion);
        var savedCategoria = await _categoriaRepositoryPort.SaveAsync(categoria);
        return MapToResponse(savedCategoria);
    }

    public async Task<CategoriaResponse> UpdateCategoriaAsync(int id, CategoriaRequest request)
    {
        var categoria = await _categoriaRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Categoria", "id", id);

        categoria.Actualizar(request.Nombre, request.Descripcion);

        var updatedCategoria = await _categoriaRepositoryPort.SaveAsync(categoria);
        return MapToResponse(updatedCategoria);
    }

    public async Task<CategoriaResponse> GetCategoriaByIdAsync(int id)
    {
        var categoria = await _categoriaRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Categoria", "id", id);

        return MapToResponse(categoria);
    }

    public async Task<IEnumerable<CategoriaResponse>> GetAllCategoriasAsync()
    {
        var categorias = await _categoriaRepositoryPort.FindAllAsync();
        return categorias.Select(MapToResponse);
    }

    public async Task<IEnumerable<CategoriaResponse>> GetAllActiveCategoriasAsync()
    {
        var categorias = await _categoriaRepositoryPort.FindAllActiveAsync();
        return categorias.Select(MapToResponse);
    }

    public async Task DeleteCategoriaAsync(int id)
    {
        if (!await _categoriaRepositoryPort.ExistsByIdAsync(id))
        {
            throw new ResourceNotFoundException("Categoria", "id", id);
        }

        await _categoriaRepositoryPort.DeleteByIdAsync(id);
    }

    private static CategoriaResponse MapToResponse(Categoria categoria)
    {
        return new CategoriaResponse
        {
            Id = categoria.Id ?? 0,
            Nombre = categoria.Nombre,
            Descripcion = categoria.Descripcion,
            FechaCreacion = categoria.FechaCreacion,
            FechaActualizacion = categoria.FechaActualizacion,
            Activo = categoria.Activo
        };
    }
}