using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;

namespace blog.Domain.Port.In;

public interface ICategoriaUseCase
{
    Task<CategoriaResponse> CreateCategoriaAsync(CategoriaRequest request);
    Task<CategoriaResponse> UpdateCategoriaAsync(int id, CategoriaRequest request);
    Task<CategoriaResponse> GetCategoriaByIdAsync(int id);
    Task<IEnumerable<CategoriaResponse>> GetAllCategoriasAsync();
    Task<IEnumerable<CategoriaResponse>> GetAllActiveCategoriasAsync();
    Task DeleteCategoriaAsync(int id);
}
