using System.Collections.Generic;
using System.Threading.Tasks;
using blog.Domain.entities;

namespace blog.Domain.Port.In
{
    public interface BlogTagUseCase
    {
        Task<BlogTag> GetBlogTagByIdAsync(int id);
        Task<IEnumerable<BlogTag>> GetAllBlogTagsAsync();
        Task CreateBlogTagAsync(BlogTag blogTag);
        Task UpdateBlogTagAsync(BlogTag blogTag);
        Task DeleteBlogTagAsync(int id);
    }
}