using blog.Domain.Models;

namespace blog.Domain.Port.Out;

public interface IBlogRepositoryPort
{
    Task<Blog> SaveAsync(Blog blog);
    Task<Blog?> FindByIdAsync(int id);
    Task<IEnumerable<Blog>> FindAllAsync();
    Task<IEnumerable<Blog>> FindAllActiveAsync();
    Task DeleteByIdAsync(int id);
    Task<bool> ExistsByIdAsync(int id);
}