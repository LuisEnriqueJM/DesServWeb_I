using blog.Domain.Models;

namespace blog.Domain.Port.Out;

public interface ITagRepositoryPort
{
    Task<Tag> SaveAsync(Tag tag);
    Task<Tag?> FindByIdAsync(int id);
    Task<IEnumerable<Tag>> FindAllAsync();
    Task<IEnumerable<Tag>> FindAllActiveAsync();
    Task DeleteByIdAsync(int id);
    Task<bool> ExistsByIdAsync(int id);
}