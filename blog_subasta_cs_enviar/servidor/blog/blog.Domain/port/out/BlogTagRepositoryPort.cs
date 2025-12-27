using System.Collections.Generic;
using System.Threading.Tasks;
using blog.Domain.entities;

namespace blog.Domain.Port.Out
{
    public interface BlogTagRepositoryPort
    {
        Task<BlogTag> GetByIdAsync(int id);
        Task<IEnumerable<BlogTag>> GetAllAsync();
        Task AddAsync(BlogTag blogTag);
        Task UpdateAsync(BlogTag blogTag);
        Task DeleteAsync(int id);
    }
}