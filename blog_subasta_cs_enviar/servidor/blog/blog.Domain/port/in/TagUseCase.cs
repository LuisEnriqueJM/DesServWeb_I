using System.Collections.Generic;
using System.Threading.Tasks;
using blog.Domain.entities;

namespace blog.Domain.Port.In
{
    public interface TagUseCase
    {
        Task<Tag> GetTagByIdAsync(int id);
        Task<IEnumerable<Tag>> GetAllTagsAsync();
        Task CreateTagAsync(Tag tag);
        Task UpdateTagAsync(Tag tag);
        Task DeleteTagAsync(int id);
    }
}