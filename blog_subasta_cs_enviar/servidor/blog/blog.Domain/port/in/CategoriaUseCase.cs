using System.Collections.Generic;
using System.Threading.Tasks;
using blog.Domain.entities;

namespace blog.Domain.Port.In
{
    public interface CategoriaUseCase
    {
        Task<Categoria> GetCategoriaByIdAsync(int id);
        Task<IEnumerable<Categoria>> GetAllCategoriasAsync();
        Task CreateCategoriaAsync(Categoria categoria);
        Task UpdateCategoriaAsync(Categoria categoria);
        Task DeleteCategoriaAsync(int id);
    }
}