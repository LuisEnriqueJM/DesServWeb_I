using blog.Domain.Models;

namespace blog.Domain.Port.Out;

public interface ICategoriaRepositoryPort
{
    Task<Categoria> SaveAsync(Categoria categoria);
    Task<Categoria?> FindByIdAsync(int id);
    Task<IEnumerable<Categoria>> FindAllAsync();
    Task<IEnumerable<Categoria>> FindAllActiveAsync();
    Task DeleteByIdAsync(int id);
    Task<bool> ExistsByIdAsync(int id);
}
