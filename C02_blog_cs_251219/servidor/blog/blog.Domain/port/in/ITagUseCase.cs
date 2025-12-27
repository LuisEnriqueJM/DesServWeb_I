using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;

namespace blog.Domain.Port.In;

public interface ITagUseCase
{
    Task<TagResponse> CreateTagAsync(TagRequest request);
    Task<TagResponse> UpdateTagAsync(int id, TagRequest request);
    Task<TagResponse> GetTagByIdAsync(int id);
    Task<IEnumerable<TagResponse>> GetAllTagsAsync();
    Task<IEnumerable<TagResponse>> GetAllActiveTagsAsync();
    Task DeleteTagAsync(int id);
}
