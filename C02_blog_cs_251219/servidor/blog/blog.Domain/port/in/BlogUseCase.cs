using System.Collections.Generic;
using System.Threading.Tasks;
using blog.Domain.entities;

namespace blog.Domain.Port.In
{
    public interface BlogUseCase
    {
        Task<Blog> GetBlogByIdAsync(int id);
        Task<IEnumerable<Blog>> GetAllBlogsAsync();
        Task CreateBlogAsync(Blog blog);
        Task UpdateBlogAsync(Blog blog);
        Task DeleteBlogAsync(int id);
    }
}