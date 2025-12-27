using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;

namespace blog.Domain.Port.In;

public interface IBlogUseCase
{
    Task<BlogResponse> CreateBlogAsync(BlogRequest request);
    Task<BlogResponse> UpdateBlogAsync(int id, BlogRequest request);
    Task<BlogResponse> GetBlogByIdAsync(int id);
    Task<IEnumerable<BlogResponse>> GetAllBlogsAsync();
    Task<IEnumerable<BlogResponse>> GetAllActiveBlogsAsync();
    Task DeleteBlogAsync(int id);
    Task<BlogResponse> ActivateBlogAsync(int id);
}
